using PVNR_VETERINARY.Models.WebOptions;
using static PVNR_VETERINARY.Models.WebOptions.LoginViewModel;

namespace PVNR_VETERINARY.Services
{
    public interface IWebOptionsService
    {
        Task<bool> SendSMS(string message, string mobile);
        Task<WebOptionsViewModel> GetCandidateDetails(
                    LoginViewModel model);

       Task InsertOTP(string hallTicket, string otp);

         Task<string> GetLatestOTP(string hallTicket);

        Task<string> SaveOptions(
    string hallTicket,
    List<SaveWebOptionModel> options, string ip);

        Task<string> FreezeOptions(
            string hallTicket,
            List<SaveWebOptionModel> options,string ip);

        Task<WebOptionsViewModel> GetPrintWebOptions(string hallTicket, string dob);


    }
}
