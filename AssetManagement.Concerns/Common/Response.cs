namespace AssetManagement.Concerns.Common
{
    public class Response<T> : ValidationResponse
    {
        public T? Data { get; set; }

        public Response()
        {
            IsSuccess = true;
        }
    }
}
