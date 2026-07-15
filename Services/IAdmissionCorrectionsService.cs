using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Models.AdmissionCorrectionsModel;

namespace PVNR_VETERINARY.Services
{
    public interface IAdmissionCorrectionsService
    {
        Task InsertOTP(string HallTicket, string OTP);
        Task<string> GetLatestOTP(string HallTicket);
        Task<AdmissionModel> GetCorrectionsData(string hallTicketNo, string dob);
        Task<bool> SendSMS(string message, string mobile);
        Task<AdmissionModel> GetCORRECTIONS(string hallTicket, string dob);
        Task<string> CorrectionValidations(AdmissionCorrectionModel Admissioncorrectionmodel);
        Task<string> InsertCandCorrectionsDetails(AdmissionCorrectionModel Admissionmodel, int SUBMIT_STATUS, string IPADDRESS);
    }
}
