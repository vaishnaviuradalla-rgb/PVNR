using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Repos;

namespace PVNR_VETERINARY.Services
{
    public class PrintAdmissionService : IPrintAdmissionService
    {
        private readonly IPrintAdmissionRepo _repo;

        public PrintAdmissionService(IPrintAdmissionRepo repo)
        {
            _repo = repo;
        }

        public async Task<PrintAdmissionModel> GetPrintAdmissionDetails(
            string EAPCET_HALL_TIC_NO,
            string DOB)
        {
            return await _repo.GetPrintAdmissionDetails(
                EAPCET_HALL_TIC_NO,
                DOB);
        }
    }
}
