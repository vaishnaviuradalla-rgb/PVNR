using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PVNR_VETERINARY.Models
{
    public class AdmissionModel
    {
        public int PH_DISABILITY_ID { get; set; }
        public string EAPCET_HALL_TIC_NO { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
        public string CAND_NAME { get; set; } = string.Empty;
        public string AADHAR_NO { get; set; }

       public string MASKED_AADHAR_NO { get; set; }
        public string FATHER_NAME { get; set; }
        public string MOTHER_NAME { get; set; }
        public string GENDER { get; set; }
        public string ADDRESS { get; set; }
        public string EMAIL { get; set; }
        public string MINORITY { get; set; }
        public string MINORITY_TYPE { get; set; }
        public string CATEGORY_NAME { get; set; }
        public string SUB_CASTE { get; set; }

        //[RegularExpression(@"^[A-Za-z]{3}\d{12}$",
        //ErrorMessage = "Please Enter Valid Caste Certificate Number")]
        public string CASTE_CERT_NO { get; set; }
        public string EWS { get; set; } 

        //[RegularExpression(@"^[A-Za-z]{3}\d{12}$",
        //ErrorMessage = "Please Enter Valid EWS Certificate Number")]
        public string EWS_NUMBER { get; set; }
        public string MOBILE_NO { get; set; }
        public string ALTERNATE_MOBILE_NO { get; set; }

        //public string DIFFERENTLY_ABLED { get; set; }

        [Column("DIFFERENTLY_ABLED(PH)")]
        public string DifferentlyAbledPH { get; set; }
        public string PH {  get; set; }
        public string? PH_CERTIFICATE_NO { get; set; }
        public string NCC { get; set; }
        public string CAP { get; set; }
        public string SP_GAMES { get; set; }
        
        public string CLASSI_STUDIED_DIST { get; set; }
        public string CLASSII_STUDIED_DIST { get; set; }
        public string CLASSIII_STUDIED_DIST { get; set; }
        public string CLASSIV_STUDIED_DIST { get; set; }
        public string CLASSV_STUDIED_DIST { get; set; }
        public string CLASSVI_STUDIED_DIST {  get; set; }
        public string CLASSVII_STUDIED_DIST { get; set; }
        public string CLASSVIII_STUDIED_DIST { get; set; }
        public string CLASSIX_STUDIED_DIST { get; set; }
        public string CLASSX_STUDIED_DIST { get; set; }
        public string CLASSXI_STUDIED_DIST { get; set; }
        public string CLASSXII_STUDIED_DIST { get; set; }
        public byte[] PHOTO { get; set; }
        public string RANK { get; set; }
        public string EAPCET_MARKS { get; set; }
        
        public string QUAL_EXAM_HALL_TIC_NO { get; set; }
        public string FLAG { get; set; }
        public bool IsDataFound { get; set; }
        public int QUAL_EXAM_ID { get; set; }
        public string QUAL_EXAM_NAME { get; set; }
        public List<SelectListItem> QualExamList { get; set; }
       = new List<SelectListItem>();

        public double QUAL_EXAM_MARKS_PERCENTAGE { get; set; }

        public IFormFile QUAL_EXAM_CERTIFICATE_FILE { get; set; } 
        public string QUAL_EXAM_CERTIFICATE { get; set; }

        public IFormFile SADAREM_CERTIFICATE_FILE { get; set; }
        public string SADAREM_CERTIFICATE { get; set; }

        public string? FARMER_QUOTA { get; set; }

        public IFormFile FARMER_FORM_1_FILE { get; set; }
        public string? FARMER_FORM_1 { get; set; }

        public IFormFile FARMER_FORM_2_FILE { get; set; }
        public string? FARMER_FORM_2 { get; set; }

        public IFormFile PAATTADAR_PASS_BOOK_1B_FILE { get; set; }
        public string? PAATTADAR_PASS_BOOK_1B { get; set; }

        public string GRIEVANCE_REQUEST { get; set; }

        //public int CAST_CATEGORY_TYPE { get; set; }
        public string CASTE_CATEGORY_TYPE { get; set; }
        public string CHECK_ELIGIBILITY_DISABILITY { get; set; }

        //public string LOCOMOTOR_DISABILITY_ELIGIBILITY { get; set; }


        public bool DECLARATION_ACCEPTED_SUBMIT { get; set; }

        public bool DECLARATION_ACCEPTED { get; set; }

        public string CASTE_CERTIFICATE { get; set; }

        public string EWS_CERTIFICATE { get; set; }

        public IFormFile CASTE_CERTIFICATE_FILE { get; set; }
        public IFormFile EWS_CERTIFICATE_FILE { get; set; }
        public string EWS_CATEGORY_TYPE { get; set; }

        public IFormFile SSC_MARKS_MEMO_FILE { get; set; }

        public string SSC_MARKS_MEMO { get; set; }

        public string LOCAL_AREA_NAME { get; set; }

        public string CAND_LOCAL_AREA_NAME { get; set; }

        public string COURSE_NAME { get; set; }

        public int COURSE_ID { get; set; }
        public string EDUCATIONAL_CERTIFICATE_I_XII { get; set; }

        public IFormFile EDUCATIONAL_CERTIFICATE_I_XII_FILE { get; set; }

        public string TRANSFER_CERTIFICATE { get; set; }

        public IFormFile TRANSFER_CERTIFICATE_FILE { get; set; }
        public string EAPCET_RANKCARD_CERTIFICATE { get; set; }
        public IFormFile EAPCET_RANKCARD_CERTIFICATE_FILE { get; set; }
        public string RESIDENCE_CERTIFICATE { get; set; }
        public IFormFile RESIDENCE_CERTIFICATE_FILE { get; set; }

        public string NCC_CERTIFICATE { get; set; }

        public IFormFile NCC_CERTIFICATE_FILE { get; set; }
        public string SPORTS_CERTIFICATE { get; set; }
        public IFormFile SPORTS_CERTIFICATE_FILE { get; set; }

        public string CAP_CERTIFICATE { get; set; }
        public IFormFile CAP_CERTIFICATE_FILE { get; set; }

        public string PAYMENT_ID{get;set;}


    }

    public class InsertAdmissionModel
    {
        public int SUBMIT_STATUS { get; set; }
        public string SADAREM_CERTIFICATE { get; set; }
        public string EAPCET_HALL_TIC_NO { get; set; }

        public string DOB { get; set; }

        public string CAND_NAME { get; set; }

        public string AADHAR_NO { get; set; }
        public string MASKED_AADHAR_NO { get; set; }

        public string FATHER_NAME { get; set; }

        public string MOTHER_NAME { get; set; }

        public string GENDER { get; set; }

        public string ADDRESS { get; set; }

        public string EMAIL { get; set; }

        public int MINORITY { get; set; }

        public int MINORITY_TYPE { get; set; }

        public int CATEGORY_ID { get; set; }

        public int CAST_CATEGORY_TYPE { get; set; }

        public string CASTE_CERT_NO { get; set; }

        public int EWS { get; set; }

        public string EWS_NUMBER { get; set; }

        public string MOBILE_NO { get; set; }

        public string ALTERNATE_MOBILE_NO { get; set; }

        public int PH { get; set; }

        public int DIFFERENTLY_ABLED_TYPE { get; set; }
        public string? PH_CERTIFICATE_NO { get; set; }

        public int NCC { get; set; }

        public int SP_GAMES { get; set; }

        public int LOCAL_AREA_ID { get; set; }
        public int CAND_LOCAL_AREA_ID { get; set; }

        public int CAP { get; set; }

        public string CLASSI_STUDIED_DIST { get; set; }
        public string CLASSII_STUDIED_DIST { get; set; }
        public string CLASSIII_STUDIED_DIST { get; set; }
        public string CLASSIV_STUDIED_DIST { get; set; }
        public string CLASSV_STUDIED_DIST { get; set; }

        public string CLASSVI_STUDIED_DIST { get; set; }

        public string CLASSVII_STUDIED_DIST { get; set; }

        public string CLASSVIII_STUDIED_DIST { get; set; }

        public string CLASSIX_STUDIED_DIST { get; set; }

        public string CLASSX_STUDIED_DIST { get; set; }

        public string CLASSXI_STUDIED_DIST { get; set; }

        public string CLASSXII_STUDIED_DIST { get; set; }

        public double QUAL_EXAM_MARKS_PERCENTAGE { get; set; }

        public string QUAL_EXAM_CERTIFICATE { get; set; }

        public string QUAL_EXAM_HALL_TIC_NO { get; set; }

        public int QUAL_EXAM_ID { get; set; }

        public string RANK { get; set; }

        public string EAPCET_MARKS { get; set; }

        public int FARMER_QUOTA { get; set; }

        public string? FARMER_FORM_1 { get; set; }

        public string? FARMER_FORM_2 { get; set; }

        public string? PAATTADAR_PASS_BOOK_1B { get; set; }

        public int GRIEVANCE_REQUEST { get; set; }
        public int? CHECK_ELIGIBILITY_DISABILITY { get; set; }
        //public int LOCOMOTOR_DISABILITY_ELIGIBILITY { get; set; }
        public string CASTE_CERTIFICATE { get; set; }
        public string EWS_CERTIFICATE { get; set; }
        public string SSC_MARKS_MEMO { get; set; }
        public int EWS_CATEGORY_TYPE { get; set; }
        public int CATEGORY_FLAG { get; set; }
        public string SUBMITTED_IP { get; set; }
        public int COURSE_ID { get; set; }
        public string? EDUCATIONAL_CERTIFICATE_I_XII { get; set; }

        public string? TRANSFER_CERTIFICATE { get; set; }

        public string? EAPCET_RANKCARD_CERTIFICATE { get; set; }

        public string? RESIDENCE_CERTIFICATE { get; set; }
        public string? NCC_CERTIFICATE { get; set; }

        public string? SPORTS_CERTIFICATE { get; set; }

        public string? CAP_CERTIFICATE { get; set; }
        public string? PAYMENT_ID { get; set; }

    }
    
}
