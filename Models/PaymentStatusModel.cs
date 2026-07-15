namespace PVNR_VETERINARY.Models
{
    public class PaymentStatusModel
    {
        public class PaymentStatusResponse
        {
            public string PAYMENT_ID { get; set; } = string.Empty;
            public string PAYMENTSTATUS { get; set; } = string.Empty;
            public string TOTAL_AMOUNT { get; set; } = string.Empty;



        }
        public class PaymentStausResponseDTO
        {
            public string paymentId { get; set; } = string.Empty;
            public string paymentStatus { get; set; } = string.Empty;
            public string totalAmount { get; set; } = string.Empty;
        }

    }
}
