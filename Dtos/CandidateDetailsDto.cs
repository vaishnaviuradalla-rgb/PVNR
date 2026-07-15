namespace PVNR_VETERINARY.Dtos
{
    public class CandidateDetailsDto
    {
        public string hallticketNum { get; set; } = string.Empty;
        public string aadharNo { get; set; } = string.Empty;
        public string candName { get; set; } = string.Empty;
        public string mobileNo { get; set; } = string.Empty;
        public string ph { get; set; } = string.Empty;
        public string categoryName { get; set; } = string.Empty;
        public string differentlyAbled { get; set; } = string.Empty;
        //public string ApplicationAmount { get; set; } = string.Empty;
        public string paymentId { get; set; } = string.Empty;
        public string dob { get; set; } = string.Empty;
        public int providerId { get; set; } 
        public int categoryId { get; set; } 
        public string applicationAmount { get; set; } = string.Empty;
        public string ProcessingFee { get; set; } = string.Empty;
        public string TotalAmount { get; set; } = string.Empty;
        public string payMode { get; set; } = string.Empty;
        public string email { get; set; } = string.Empty;

        public int phId {  get; set; }
        //public int ews {  get; set; }
        //public string ewsNum {  get; set; } = string.Empty;
        public string flag {  get; set; } = string.Empty;
    }
}
