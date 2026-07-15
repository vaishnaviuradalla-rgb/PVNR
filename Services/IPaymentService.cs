using PVNR_VETERINARY.Dtos;
using PVNR_VETERINARY.Models.Common;
using static PVNR_VETERINARY.Models.PaymentModel;
using static PVNR_VETERINARY.Models.PaymentStatusModel;

namespace PVNR_VETERINARY.Services
{
    public interface IPaymentService
    {
        Task<CandidateDetailsDto> GetCandidateDetails(string hallticketnumber,string dob);

        Task<ApiResponse<PaymentResponseModel>> InitiatePayment(string payMode);

        Task<List<PaymentStausResponseDTO>> CheckApplicantPaymentStatusService(string ApplicationNumber, string MobileNumber);

        Task<PaymentAmountResponse> CalculateFinalAmounts(PaymentAmountRequest request);

       


    }
}
