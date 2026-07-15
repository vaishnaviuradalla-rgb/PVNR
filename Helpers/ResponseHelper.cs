using PVNR_VETERINARY.Models.Common;

namespace PVNR_VETERINARY.Helpers
{
    public static class ResponseHelper
    {
        public static ApiResponse<T> Success<T>(
            T data,
            string message = "Success")
        {
            return new ApiResponse<T>
            {
                Status = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> Fail<T>(
            string message,
            List<string> errors = null)
        {
            return new ApiResponse<T>
            {
                Status = false,
                Message = message,
                Errors = errors
            };
        }
    }
}
