using System.ComponentModel.DataAnnotations;
using System.Runtime.Intrinsics.Arm;

namespace PVNR_VETERINARY.Models
{
    public class PrintReceiptViewModel
    {
        [Required(ErrorMessage = "Please Enter PaymentID")]
        public string paymentRefNumber { get; set; } = string.Empty;

        public class GetCandDetails
        {
//            EAPCET_HALL_TIC_NO CAND_NAME   FATHER_NAME DOB GENDER CATEGORY_NAME   MOBILE_NO PAYMENT_REF PAYMENT_ID PAYMENT_DATE TOTAL_AMOUNT
//2511D07601	RAM CHITTIMALLA VENKATESHWARLU	11/08/2008	M BC_B	8490554287	CF20260518175923622b69abf PV6000000093	2026-05-18 17:59:49.887


            public string EAPCET_HALL_TIC_NO { get; set; } = string.Empty;
            public string PAYMENT_ID { get; set; } = string.Empty;

            public string CAND_NAME { get; set; } = string.Empty;
            public string FATHER_NAME { get; set; } = string.Empty;

            public string DOB { get; set; } = string.Empty;
            public string GENDER { get; set; } = string.Empty;

            public string CATEGORY_NAME { get; set; } = string.Empty;
            public string MOBILE_NO { get; set; } = string.Empty;

            public string TOTAL_AMOUNT { get; set; } = string.Empty;
            public string PAYMENT_REF { get; set; } = string.Empty;   
            
            public string PAYMENT_DATE { get; set; } = string.Empty;
        }
    }
}
