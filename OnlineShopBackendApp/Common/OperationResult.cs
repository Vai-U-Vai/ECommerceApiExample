namespace OnlineShopBackendApp.Common
{
    // Класс для возврата результата
    public class OperationResult<T>
    {
        public bool Success { get; set; }
        public string? ErrorMessage { get; set; }
        public T? Data { get; set; }
        public ErrorMessages ErrorType { get; set; } // Новое поле

        public static OperationResult<T> SuccessResult(T data)
        {
            return new OperationResult<T> { Success = true, Data = data };
        }

        public static OperationResult<T> ErrorResult(string errorMessage, ErrorMessages errorType)
        {
            return new OperationResult<T> { Success = false, ErrorMessage = errorMessage, ErrorType = errorType };
        }

        public static OperationResult<T> ErrorResult(string errorMessage)
        {
            return new OperationResult<T> { Success = false, ErrorMessage = errorMessage};
        }

        public static OperationResult<T> ErrorResult(ErrorMessages errorType)
        {
            return new OperationResult<T> { Success = false, ErrorType = errorType };
        }
        public static OperationResult<T> NoContent()
        {
            return new OperationResult<T> { Success = true };
        }
    }

}
