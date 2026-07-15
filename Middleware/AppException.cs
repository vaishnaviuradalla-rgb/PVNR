namespace PVNR_VETERINARY.Middleware
{
    public class AppException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }

        public AppException(string message, string errorCode, int statusCode): base(message)
        {
            ErrorCode = errorCode;
            StatusCode = statusCode;
        }
    }
}
