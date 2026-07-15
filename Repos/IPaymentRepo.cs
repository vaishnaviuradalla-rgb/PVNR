
using PVNR_VETERINARY.Dtos;
using PVNR_VETERINARY.Models;
using static PVNR_VETERINARY.Models.FalgModel;
using static PVNR_VETERINARY.Models.PaymentModel;
using static PVNR_VETERINARY.Models.PaymentStatusModel;
using static PVNR_VETERINARY.Models.PrintReceiptViewModel;

namespace PVNR_VETERINARY.Repos
{
    public interface IPaymentRepo
    {
        Task<List<CandidateModel>> GetCandidateDetails(string htno, string dob);
        Task<string> GenPaymentId(string GUID);

        Task<string> InsertPaymentLogAsync(PaymentLogDto dto);
        Task<List<CheckPaymentStatus>> CHECK_PAYMENT_STATUS(CandidateDetailsDto model);

        Task<CheckApplicationFeeAmountResponse> CheckApplicationFeeAmount(string paymentId);

        Task<FlagModel> UpdatePaymentDetails(string PaymentFeeID, string UpdatedIP, string PaymentRef,string updated_by);
        Task<List<PaymentStatusResponse>> CheckPaymentStatus(string ApplicationNo, string MobileNo);

        Task<PaymentGetbyPaymentIdmdoel> PAYMENT_GETBY_PAYMENT_ID(string paymentId);

        Task<List<GetCandDetails>> GetCandidateDetails(string paymentId);

        Task<AmountMasterDto?> GetAmountDetails(string cetName, int categoryId, int providerId);


    }
}
