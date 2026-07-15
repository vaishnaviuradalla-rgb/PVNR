using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Vml.Spreadsheet;

namespace PVNR_VETERINARY.Models
{
    public class CandidateModel
    {
        //PAYMENT_ID	PVNR_VET_CAND_ID	EAPCET_HALL_TIC_NO	DOB	CAND_NAME	AADHAR_NO	FATHER_NAME	MOTHER_NAME	GENDER	ADDRESS	EMAIL	MINORITY	MINORITY_TYPE	CATEGORY_ID	CAST_CATEGORY_TYPE	CASTE_CERT_NO	EWS	EWS_NUMBER	MOBILE_NO	ALTERNATE_MOBILE_NO	PH	DIFFERENTLY_ABLED_TYPE	NCC	SP_GAMES	LOCAL_AREA_ID	CAP	CLASSVI_STUDIED_DIST	CLASSVII_STUDIED_DIST	CLASSVIII_STUDIED_DIST	CLASSIX_STUDIED_DIST	CLASSX_STUDIED_DIST	CLASSXI_STUDIED_DIST	CLASSXII_STUDIED_DIST	QUAL_EXAM_MARKS_PERCENTAGE	QUAL_EXAM_CERTIFICATE	QUAL_EXAM_HALL_TIC_NO	QUAL_EXAM_ID	RANK	EAPCET_MARKS	FARMER_QUOTA	FARMER_FORM_1	FARMER_FORM_2	PAATTADAR_PASS_BOOK_1B	GRIEVANCE_REQUEST	PH_CERTIFICATE_NO	SUBMIT_STATUS	SUBMIT_DATE	SUBMITTED_IP	IS_WEB_OPTIONS_FREEZED	WEB_OPTIONS_FREEZED_DATE	WEB_OPTIONS_IP	PAYMENT_STATUS	APPLICATION_NUMBER	PAYMENT_DATE	PAYMENT_IP	CATEGORY_ID	CATEGORY_NAME
        //NULL	2	2511S04095	2005-03-24	CHITTIMALLA RAMU    XXXXXXXX1084 CHITTIMALLA VENKATESHWARLU CHITTIMALLA LEELAVATHI M	2-123, NALLABELLY, WARDHANPET, WARANGAL, TELANGANA, 506310	rajkumar.athyam @aptonline.dev   0	0	3	3	CND022019131895 0	NA  8897554287	NULL    1	1	0	0	1	0	2	2	2	2	2	2	2	NULL NULL	2251205437	1	33242	49.637521	0	NULL NULL    NULL    0	NA Y         	2026-05-18 15:06:14.813	::1	NULL NULL    NULL NULL    NULL NULL    NULL    3	BC_B
        public string EAPCET_HALL_TIC_NO { get; set; } = string.Empty;
        public string AADHAR_NO { get; set; } = string.Empty;
        public string CAND_NAME { get; set; } = string.Empty;
        public string MOBILE_NO { get; set; } = string.Empty;
        public int PH { get; set; }
        public string CATEGORY_NAME { get; set; } = string.Empty;
        public int CATEGORY_ID { get; set; }
        public string DIFFERENTLY_ABLED { get; set; } = string.Empty;
        public string DOB { get; set; } = string.Empty;
        public string FATHER_NAME { get; set; } = string.Empty;
        public string MOTHER_NAME { get; set; } = string.Empty;
        public string GENDER { get; set; } = string.Empty;
        public string ADDRESS { get; set; } = string.Empty;
        public string EMAIL { get; set; } = string.Empty;
        public int EWS { get; set; } 
        public string EWS_NUMBER { get; set; } = string.Empty;
        public string FLAG { get; set; } = string.Empty;


    }
}
