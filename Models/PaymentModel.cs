namespace PVNR_VETERINARY.Models
{
    public class PaymentModel
    {
        public class CheckPaymentStatus
        {
            public string PAYMENT_ID { get; set; } = string.Empty;
            public string PAYMENTSTATUS { get; set; } = string.Empty;
            public double TOTAL_PAYMENT { get; set; }
            public string updatedIp { get; set; } = string.Empty;
            public string ApplicationNUMBER { get; set; } = string.Empty;
            public string PaymentRefNumber { get; set; } = string.Empty;

        }

        public class PaymentResponseModel
        {
            public bool Success { get; set; }
            public string? Status { get; set; } = string.Empty;
            public string? Message { get; set; } = string.Empty;
            public string? PaymentId { get; set; }
            public string? RedirectUrl { get; set; }

        }
              
        public class PaymentAmountRequest
        {

            public int CategoryId { get; set; }
            public int Ph { get; set; }
            public string PayMode { get; set; } = string.Empty;  //PayMode
        }

        public class PaymentAmountResponse
        {
            public bool Success { get; set; }

            public string Message { get; set; } = string.Empty;

            public decimal ApplicationFee { get; set; }

            public decimal ProcessingFee { get; set; }

            public decimal Tax { get; set; }

            public decimal FinalProcessingFee { get; set; }

            public decimal TotalAmount { get; set; }

            public decimal FinalExamFee { get; set; }

            public int CategoryId { get; set; }
        }

        public class AmountMasterDto
        {
            public decimal APPLICATION_FEE { get; set; }

            public decimal PROCESSING_FEE { get; set; }

            public decimal TAX { get; set; }

            public decimal FINAL_PROCESSING_FEE { get; set; }

            public decimal TOTAL_AMOUNT { get; set; }
        }


        public class CheckApplicationFeeAmountResponse
        {
            //        EXAM_FEE LATE_FEE    PROCESSING_FEE TOTAL_AMOUNT    STATUS HALL_TIC_NO
            //500.00	0.00	23.60	523.60	1	545645456

            public double EXAM_FEE { get; set; }
            public double LATE_FEE { get; set; }
            public double PROCESSING_FEE { get; set; }
            public double TOTAL_AMOUNT { get; set; }
            public int STATUS { get; set; }
            public string EAPCET_HALL_TIC_NO { get; set; } = string.Empty;
        }
    }
}
