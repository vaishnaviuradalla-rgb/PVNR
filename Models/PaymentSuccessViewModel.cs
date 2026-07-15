namespace PVNR_VETERINARY.Models
{
    public class PaymentSuccessViewModel
    {
        public string ReferenceId { get; set; } = string.Empty;
    }

    //PAYMENTGETBYPAYMENTIDMdoel
    public class PaymentGetbyPaymentIdmdoel
    {
        public string PAYMENT_ID { get; set; } = string.Empty;
        public string CAND_NAME { get; set; } = string.Empty;
        public string EAPCET_HALL_TIC_NO { get; set; } = string.Empty;
        public string MOBILE_NO { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
        public double TOTAL_PAYMENT { get; set; }
        public string PAYMENT_REF_NUMBER { get; set; } = string.Empty;
        public string CET_HALL_TIC_NO { get; set; } = string.Empty;
        public string PAYMENT_REF { get; set; } = string.Empty;
        public string EMAIL_ID { get; set; } = string.Empty;

    }




    //PAYMENTGETBYPAYMENTIDDto
    public class PaymentGetbyPaymentIdDto
    {
        public string PaymentId { get; set; } = string.Empty;
        public string ReferenceId { get; set; } = string.Empty;
        public string CandidateName { get; set; } = string.Empty;
        public string HallTicketNo { get; set; } = string.Empty;
        public string MobileNo { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
        public double TotalAmount { get; set; }
        public string PaymentRefNo { get; set; } = string.Empty;
        public bool ShowProceed { get; set; } /*= string.Empty;*/
        public bool ShowKeyObj { get; set; } /*= string.Empty;*/
        public int TYPE_OF_CET_ID { get; set; }

    }
}
