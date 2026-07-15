namespace PVNR_VETERINARY.Helpers
{
    public interface ISMSService
    {

        Task<bool> SendSMS(string mobileNo, string cetName, string name, string referenceID, string amount, string cetMsg);
    }
}
