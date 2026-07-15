namespace PVNR_VETERINARY.Models.WebOptions
{
    public class WebOptionsViewModel
    {
        public CandidateDetails? CandidateDetails { get; set; }

        public List<AvailableCollegeModel> AvailableColleges { get; set; } = new();

        public List<SelectedCollegeModel> SelectedColleges { get; set; } = new();

        public string? FLAG { get; set; }
    }
}
