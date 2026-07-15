

using Microsoft.AspNetCore.Mvc.Rendering;
using PVNR_VETERINARY.Models;

namespace PVNR_VETERINARY.Services
{
    public interface IAdmissionService
    {

        Task<AdmissionModel> GetStudentAdmissionData(string hallTicket, string dob);
        Task<string> InsertAdmissionData(InsertAdmissionModel insertmodel);
        Task<string> Validations(AdmissionModel Admissionmodel);
        Task<string> InsertCandDetails(AdmissionModel Admissionmodel, int SUBMIT_STATUS, string IPADDRESS);

        Task<string> ConfirmCandDetails(string EapcetHallticketNo, string Dob, string ipaddress);


        
    }
}
