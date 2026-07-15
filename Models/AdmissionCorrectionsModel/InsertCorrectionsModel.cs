namespace PVNR_VETERINARY.Models.AdmissionCorrectionsModel
{
    public class InsertCorrectionsModel
    {
        public string EAPCET_HALL_TIC_NO { get; set; }
        public string DOB { get; set; }
        public string PAYMENT_ID { get; set; }
        public string AADHAR_NO { get; set; }

        public string CAND_NAME { get; set; }
        public string FATHER_NAME { get; set; }
        public string MOTHER_NAME { get; set; }
        public string GENDER { get; set; }

        public int EWS { get; set; }
        public string EWS_NUMBER { get; set; }
        public string EWS_CERTIFICATE { get; set; }
        public int EWS_CATEGORY_TYPE { get; set; }

        public string SSC_MARKS_MEMO { get; set; }

        public int NCC { get; set; }
        public string NCC_CERTIFICATE { get; set; }

        public int CAP { get; set; }
        public string CAP_CERTIFICATE { get; set; }

        public int SP_GAMES { get; set; }
        public string SPORTS_CERTIFICATE { get; set; }

        public string? CLASSI_STUDIED_DIST { get; set; }
        public string? CLASSII_STUDIED_DIST { get; set; }
        public string? CLASSIII_STUDIED_DIST { get; set; }
        public string? CLASSIV_STUDIED_DIST { get; set; }
        public string? CLASSV_STUDIED_DIST { get; set; }
        public string? CLASSVI_STUDIED_DIST { get; set; }
        public string? CLASSVII_STUDIED_DIST { get; set; }
        public string? CLASSVIII_STUDIED_DIST { get; set; }
        public string? CLASSIX_STUDIED_DIST { get; set; }
        public string? CLASSX_STUDIED_DIST { get; set; }
        public string? CLASSXI_STUDIED_DIST { get; set; }
        public string? CLASSXII_STUDIED_DIST { get; set; }

        public string EDUCATIONAL_CERTIFICATE_I_XII { get; set; }

        public int CAND_LOCAL_AREA_ID { get; set; }

        public string QUAL_EXAM_HALL_TIC_NO { get; set; }

        public string? RESIDENCE_CERTIFICATE { get; set; }
        public double? QUAL_EXAM_MARKS_PERCENTAGE { get; set; }
        public string QUAL_EXAM_CERTIFICATE { get; set; }
        public int QUAL_EXAM_ID { get; set; }

        public byte? FARMER_QUOTA { get; set; }
        public string FARMER_FORM_1 { get; set; }
        public string FARMER_FORM_2 { get; set; }
        public string PAATTADAR_PASS_BOOK_1B { get; set; }

        public int? CHECK_ELIGIBILITY_DISABILITY { get; set; }

        public string CREATED_IP { get; set; }

        public string CASTE_CERTIFICATE { get; set; }
        public string SADAREM_CERTIFICATE { get; set; }
        public string TRANSFER_CERTIFICATE { get; set; }
        public string EAPCET_RANKCARD_CERTIFICATE{ get; set; }


    }
}
