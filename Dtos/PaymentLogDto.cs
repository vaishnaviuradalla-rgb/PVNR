using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace PVNR_VETERINARY.Dtos
{
    public class PaymentLogDto
    {
        public string PaymentId { get; set; } = string.Empty;
        public string ApplicationNo { get; set; } = string.Empty;
        public string PayMode { get; set; } = string.Empty;
        public string HallTicketNo { get; set; } = string.Empty;
        public string CandName { get; set; } = string.Empty;
        public string Dob { get; set; } = string.Empty;
        public int categoryId { get; set; } 
        public string Phone { get; set; } = string.Empty;
        public string totalAmount { get; set; } = string.Empty;
        public string applictionAmount { get; set; } = string.Empty;
        public string processingFee { get; set; } = string.Empty;
        public string CreatedDate { get; set; } = string.Empty;
        public string CreatedIP { get; set; } = string.Empty;
        public int PaymentProviderId { get; set; }
        public int ph { get; set; }
        public string aadharnum { get; set; } = string.Empty;
        //public int ews { get; set; }
        //public string ewsNum { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;
    }
}
