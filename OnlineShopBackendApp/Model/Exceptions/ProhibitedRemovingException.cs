namespace OnlineShopBackendApp.Model.Exceptions
{
    // ProhibitedRemovingException - ошибка запрещенного удаления
    public class ProhibitedRemovingException : ApplicationException
    {
        public ProhibitedRemovingException(string message) :
            base(message)
        {

        }
    }
}
