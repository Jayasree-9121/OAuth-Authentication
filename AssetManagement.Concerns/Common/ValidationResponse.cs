namespace AssetManagement.Concerns.Common
{
    public class ValidationResponse
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; } = string.Empty;

        public ValidationResponse() 
        {
            IsSuccess = false;
            Message = string.Empty;
        }

        public ValidationResponse(string message, bool isSuccess = false)
        {
            IsSuccess = isSuccess;
            Message = message;
        }
    }
}
