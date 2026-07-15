using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Services;

namespace PVNR_VETERINARY.Controllers
{
    public class PrintAdmissionController : Controller
    {

        private readonly IPrintAdmissionService _service;

        public PrintAdmissionController(
            IPrintAdmissionService service)
        {
            _service = service;
        }

        public async Task<IActionResult> PrintAdmissionGet( string EAPCET_HALL_TIC_NO,string DOB)
        {
            if (string.IsNullOrEmpty(EAPCET_HALL_TIC_NO) &&
        string.IsNullOrEmpty(DOB))
            {
                return View("PrintAdmissionPage");
            }

            // VALIDATIONS
            if (string.IsNullOrWhiteSpace(EAPCET_HALL_TIC_NO))
            {
                TempData["ValidationError"] = "Please Enter Hall Ticket Number";

                return View("PrintAdmissionPage");
            }

            if (string.IsNullOrWhiteSpace(DOB))
            {
                TempData["ValidationError"] = "Please Select DOB";

                return View("PrintAdmissionPage");
            }

            var data = await _service.GetPrintAdmissionDetails(EAPCET_HALL_TIC_NO.Trim(), DOB.Trim());

            // Payment not done
            if (data.FLAG == "PAYMENT_NOT_DONE")
            {
                TempData["ValidationError"] =
                    "Application submitted successfully, but payment is not completed.";

                return RedirectToAction("HomePage", "Home");
            }

            if (data != null &&
                data.EAPCET_HALL_TIC_NO != null &&
                data.DOB != null)
            {
                return View("PrintAdmissionPage", data);
            }
            else
            {
                TempData["ValidationError"] = "Data Not Found";

                return View("PrintAdmissionPage");
            }

        }
        
    }
}
