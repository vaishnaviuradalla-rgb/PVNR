using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Models.AdmissionCorrectionsModel;

namespace PVNR_VETERINARY.Repos
{
    public interface IAdmissionCorrectionsRepo
    {
         Task InsertCandOTP(string HallTicket, string OTP);
         Task<string> GetLatestCandOTP(string HallTicket);
        Task<AdmissionModel> GetCorrectionsCandData(string hallTicketNo, string dob);
        Task<AdmissionModel> GetCorrections(string hallTicket, string dob);
        Task<string> UpdateCandidateCorrections(InsertCorrectionsModel model);
    }
}
