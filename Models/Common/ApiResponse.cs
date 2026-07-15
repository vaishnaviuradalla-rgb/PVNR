namespace PVNR_VETERINARY.Models.Common
{
    public class ApiResponse<T>
    {
        public bool Status { get; set; }

        public string Message { get; set; } = string.Empty;

        public T Data { get; set; }

        public List<string> Errors { get; set; }
    }
}
