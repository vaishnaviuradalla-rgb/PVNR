using PVNR_VETERINARY.Models;

namespace PVNR_VETERINARY.Services
{
    public interface IPrintAdmissionService
    {
            Task<PrintAdmissionModel> GetPrintAdmissionDetails(
                string EAPCET_HALL_TIC_NO,
                string DOB);
        
    }
}

