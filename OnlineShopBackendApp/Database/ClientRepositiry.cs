using Microsoft.EntityFrameworkCore;
using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Model;

namespace OnlineShopBackendApp.Database
{
    public class ClientRepositiry : IClientRepository
    {
        private readonly ApplicationDbContext _context;

        public ClientRepositiry(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------------------------- Регистрируем клиента -----------------------
        public async Task<OperationResult<Client>> RegistrationAsync(Client client)
        {
            // Проверка возраста клиента
            if (client.BirthDate > DateTime.Now.AddYears(-18))
            {
                return OperationResult<Client>.ErrorResult("Client must be at least 18 years old.");
            }

            // Проверка уникальности Email
            if (await _context.Clients.AnyAsync(c => c.Email == client.Email))
            {
                return OperationResult<Client>.ErrorResult("Email is already registered.");
            }

            // Добавление клиента в базу данных
            _context.Clients.Add(client);
            await _context.SaveChangesAsync();

            return OperationResult<Client>.SuccessResult(client);
        }

        // ------------------------------------- Ищем по id -----------------------
        public async Task<OperationResult<Client>> GetClientByIdAsync(int id)
        {
            var result = await _context.Clients.FindAsync(id);
            if (result == null)
            {
                return OperationResult<Client>.ErrorResult($"No client whith id {id}");
            }
            return OperationResult<Client>.SuccessResult(result);
        }

        // ------------------------------------- Ищем всех клиентов -----------------------
        public async Task<IEnumerable<Client>> GetClientsAsync()
        {
            return await _context.Clients.ToListAsync();
        }


        // ------------------------------------- Изменить клиента -----------------------
        public async Task<OperationResult<Client>> UpdateAsync(Client client)
        {
            // Проверка существования клиента в базе данных
            if (!await _context.Clients.AnyAsync(c => c.Id == client.Id))
            {
               return OperationResult<Client>.ErrorResult("Client not found.");
            }
         
            _context.Clients.Update(client);
            await _context.SaveChangesAsync();
            return OperationResult<Client>.SuccessResult(client);
        }
    }
}
