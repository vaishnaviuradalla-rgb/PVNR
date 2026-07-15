namespace PVNR_VETERINARY.Services
{
    public interface IConnectedService
    {
        Task<string[]> PaymentReverificationStatus(string paymentId, string serviceId);
    }
}
