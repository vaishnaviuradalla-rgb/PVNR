using PVNR_VETERINARY.Models.WebOptions;
using PVNR_VETERINARY.Repos;
using static PVNR_VETERINARY.Models.WebOptions.LoginViewModel;

namespace PVNR_VETERINARY.Services
{
    public class WebOptionsService:IWebOptionsService
    {
        private readonly IWebOptionsRepo _webOptionsRepo;

        public WebOptionsService(
            IWebOptionsRepo webOptionsRepo)
        {
            _webOptionsRepo = webOptionsRepo;
        }

        public async Task<bool> SendSMS(string message, string mobile)
        {
            try
            {
                var smsClient = new TSCHE_SMS.PaymentReverificationSoapClient(
    TSCHE_SMS.PaymentReverificationSoapClient.EndpointConfiguration.PaymentReverificationSoap);

                var response = await smsClient.TSCHE_SMSAsync(
                    message,
                    mobile,
                    "PVNRH");

                bool status = response.Body.TSCHE_SMSResult;

                return status;
            }
            catch
            {
                return false;
            }
        }

        public async Task<WebOptionsViewModel> GetCandidateDetails(
            LoginViewModel model)
        {
            return await _webOptionsRepo
                .GetWebOptionsData(
                    model.HallTicketNumber,
                    model.DateOfBirth);
        }

        public async Task InsertOTP(string hallTicket, string otp)
        {
            await _webOptionsRepo.InsertOTP(hallTicket, otp);
        }

        public async Task<string> GetLatestOTP(string hallTicket)
        {
            return await _webOptionsRepo.GetLatestOTP(hallTicket);
        }

        public async Task<string> SaveOptions(
    string hallTicket,
    List<SaveWebOptionModel> options ,string ip)
        {
            return await _webOptionsRepo.SaveOptions(hallTicket, options,ip);
        }

        public async Task<string> FreezeOptions(
            string hallTicket,
            List<SaveWebOptionModel> options,string ip)
        {
            return await _webOptionsRepo.FreezeOptions(hallTicket, options,ip);
        }

        public async Task<WebOptionsViewModel> GetPrintWebOptions(string hallTicket, string dob)
        {
            return await _webOptionsRepo.GetPrintWebOptions(hallTicket, dob);
        }



    }
}
