using PVNR_VETERINARY.Models.WebOptions;

namespace PVNR_VETERINARY.Repos
{
    public interface IWebOptionsRepo
    {
        Task<WebOptionsViewModel> GetWebOptionsData(
            string hallTicketNo,
            string dob);
        Task InsertOTP(string hallTicket, string otp);
        Task<string> GetLatestOTP(string hallTicket);
        Task<string> SaveOptions(
    string hallTicket,
    List<SaveWebOptionModel> options,string ip);

        Task<string> FreezeOptions(
            string hallTicket,
            List<SaveWebOptionModel> options,string ip);

        Task<WebOptionsViewModel> GetPrintWebOptions(string hallTicket, string dob);

    }
}
