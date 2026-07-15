namespace PVNR_VETERINARY.Models.WebOptions
{
    public class WebOptionsPrintViewModel
    {
        public string? EAPCET_HALL_TIC_NO { get; set; }

        public string? DOB { get; set; }

        public string? CAND_NAME { get; set; }

        public string? AADHAR_NO { get; set; }

        public string? FATHER_NAME { get; set; }

        public string? GENDER { get; set; }

        public string? CATEGORY_NAME { get; set; }

        public string? MOBILE_NO { get; set; }

        public List<WebOptionItem>? WebOptions { get; set; }
    }

    public class WebOptionItem
    {
        public string? DISCIPLINE { get; set; }

        public string? COLLEGE { get; set; }

        public string? UNIVERSITY { get; set; }
    }
}