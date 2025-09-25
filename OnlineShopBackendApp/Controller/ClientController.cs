using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Database;
using OnlineShopBackendApp.Model;

namespace OnlineShopBackendApp.Controller
{
    [Route("api/clients")]
    [ApiController]
    public class ClientController : ControllerBase
    {
        private readonly ClientScenarios _clientScenarios;


        public ClientController(ClientScenarios clientScenarios)
        {
            _clientScenarios = clientScenarios;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllClientsAsync()
        {
            var clients = await _clientScenarios.GetClientsAsync();
            return Ok(clients);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetClientByIdAsync(int id)
        {
            var client = await _clientScenarios.GetClientByIdAsync(id);
            if (!client.Success)
            {
                return NotFound(); // Возвращает 404, если клиент не найден
            }
            return Ok(client); // Возвращает 200 и данные клиента

        }

        [HttpPost("reg")]
        public async Task<IActionResult> RegistrationAsync(Client client)
        {           
         var result = await _clientScenarios.RegistrationAsync(client);
            if (!result.Success)
            {
                // Обработка ошибок в зависимости от сообщения об ошибке
                return result.ErrorMessage switch
                {
                    "Client must be at least 18 years old." => BadRequest("Client must be at least 18 years old."),
                    "Email is already registered." => Conflict("Email is already registered."),
                    _ => BadRequest("An unknown error occurred.")
                };
            }
                
            // Если регистрация прошла успешно, возвращаем клиента и статус 201 Created
            // Сформируйте URL для нового клиента вручную
            var url = Url.Action(nameof(GetClientByIdAsync), new { id = result.Data!.Id });

            // Возвращаем статус 201 Created и указываем URL для нового клиента
            return Created(url, result.Data);

        }

        [HttpPatch]
        public async Task<IActionResult> UpdateAsync(Client client)
        {           
            try
            {
                await _clientScenarios.UpdateAsync(client);
                return NoContent(); // Возвращает 204 No Content после успешного обновления
            }
            catch (KeyNotFoundException)
            {
                return NotFound(); // Возвращает 404, если клиент не найден
            }
        } 
    }
}
