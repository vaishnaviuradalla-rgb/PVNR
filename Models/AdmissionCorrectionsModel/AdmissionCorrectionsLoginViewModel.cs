using System.ComponentModel.DataAnnotations;

namespace PVNR_VETERINARY.Models.AdmissionCorrectionsModel
{
    public class AdmissionCorrectionsLoginViewModel
    {
        [Required]
        [Display(Name = "Hall Ticket Number")]
        public string? HallTicketNumber { get; set; }

        [Required]
        [Display(Name = "Date of Birth")]
        public string? DateOfBirth { get; set; }
    }
}
