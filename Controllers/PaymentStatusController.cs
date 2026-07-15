using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Services;

namespace PVNR_VETERINARY.Controllers
{
    public class PaymentStatusController : Controller
    {
        private readonly ILogger<PaymentStatusController> _logger;
        private readonly IPaymentService _service;

        public PaymentStatusController(ILogger<PaymentStatusController> logger, IPaymentService service)
        {
            _logger = logger;
            _service = service;
        }
        public IActionResult PaymentStatus()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> ValidateAndRedirect(string ApplicationNumber, string MobileNumber)
        {
            try
            {
                if (string.IsNullOrEmpty(ApplicationNumber) || string.IsNullOrEmpty(MobileNumber))
                {
                    return Json(new { success = false, message = "Please Enter required fields" });
                }
                if (string.IsNullOrWhiteSpace(ApplicationNumber))
                {
                    return Json(new { success = false, message = "Hallticket Number is required" });
                }

                if (MobileNumber.Length != 10)
                {
                    return Json(new { success = false, message = "Please Enter Valid mobile number" });
                }
                var data = await _service.CheckApplicantPaymentStatusService(ApplicationNumber, MobileNumber);


                if (data == null || !data.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Hallticket Number or Mobile Number"
                    });
                }

                return Json(new
                {
                    success = true,
                    data = data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ValidateAndRedirect Method");

                return Json(new { success = false, message = "Server error" });
            }
        }

    }
}
