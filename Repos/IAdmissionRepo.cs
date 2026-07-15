
using Microsoft.AspNetCore.Mvc.Rendering;
using PVNR_VETERINARY.Models;

namespace PVNR_VETERINARY.Repos
{
    public interface IAdmissionRepo
    {
        Task<AdmissionModel> GetStudentAdmissionData(string hallTicket, string dob);
       
        Task<string> InsertAdmissionData(InsertAdmissionModel model);
        Task<string> ConfirmAdmissionData(string EapcetHallticketNo, string Dob, string ipaddress);
        
        
    }
}
