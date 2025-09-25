using OnlineShopBackendApp.Common;
using OnlineShopBackendApp.Database;

namespace OnlineShopBackendApp.Model
{
   public interface IClientRepository
    {
        //зарегистрировать клиента
        Task<OperationResult<Client>> RegistrationAsync(Client client);
        
        //получить список клиентов
        Task<IEnumerable<Client>> GetClientsAsync();

        //получить клиента по id
        Task<OperationResult<Client>> GetClientByIdAsync(int id);

        //редактировать данные клиента
        Task<OperationResult<Client>> UpdateAsync(Client client);

    }
}
