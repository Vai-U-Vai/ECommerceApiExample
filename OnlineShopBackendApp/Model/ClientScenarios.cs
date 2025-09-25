using Microsoft.AspNetCore.Mvc;
using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Database;

namespace OnlineShopBackendApp.Model
{
    public class ClientScenarios
    {
        private readonly IClientRepository _clientRepository;
        public ClientScenarios(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        // ------------------------------------- Регистрируем клиента -----------------------
        public async Task<OperationResult<Client>> RegistrationAsync(Client client)
        {
            return await _clientRepository.RegistrationAsync(client);
        }

        // ------------------------------------- Ищем по id -----------------------
        public async Task<OperationResult<Client>> GetClientByIdAsync(int id)
        {
            return await _clientRepository.GetClientByIdAsync(id);
        }

        // ------------------------------------- Ищем всех клиентов -----------------------
        public async Task<IEnumerable<Client>> GetClientsAsync()
        {
            return await _clientRepository.GetClientsAsync();
        }

        // ------------------------------------- Изменить клиента -----------------------
        public async Task<OperationResult<Client>> UpdateAsync(Client client)
        {          
            return await _clientRepository.UpdateAsync(client);
        }
    }
}
