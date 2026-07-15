using System.ComponentModel.DataAnnotations;

namespace PVNR_VETERINARY.Models.WebOptions
{

    // LOGIN PAGE MODEL
    public class LoginViewModel
    {
        [Required]
        [Display(Name = "Hall Ticket Number")]
        public string? HallTicketNumber { get; set; }

        [Required]
        [Display(Name = "Date of Birth")]
        public string? DateOfBirth { get; set; }
    }




}