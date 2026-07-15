namespace PVNR_VETERINARY.Helpers
{
    public class IPAddressService : IIPAddressService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public IPAddressService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetIPAddress()
        {
            var context = _httpContextAccessor.HttpContext;

            if (context == null)
                return "IP Not Available";

            var ipAddress = context.Connection.RemoteIpAddress?.ToString();

            // Handle proxy / load balancer case
            if (context.Request.Headers.ContainsKey("X-Forwarded-For"))
            {
                ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            }

            return ipAddress ?? "IP Not Found";
        }
    }
}
