using PVNR_VETERINARY.Models;

namespace PVNR_VETERINARY.Repos
{
    public interface IPrintAdmissionRepo
    {
            Task<PrintAdmissionModel> GetPrintAdmissionDetails(
                string EAPCET_HALL_TIC_NO,
                string DOB);
        
    }
}
