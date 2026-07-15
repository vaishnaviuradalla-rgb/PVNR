using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Services;
using static PVNR_VETERINARY.Models.PaymentModel;


namespace PVNR_VETERINARY.Controllers
{
    [PaymentDeadlineFilter]
    public class PaymentGatewayController : Controller
    {
        private readonly IPaymentService _paymentservice;
        private readonly ILogger<PaymentGatewayController> _logger;
        public PaymentGatewayController(IPaymentService service, ILogger<PaymentGatewayController> logger)
        {
            _paymentservice = service;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult PaymentPage(string hallticket, string dateofbirth)
        {
            
            if (string.IsNullOrEmpty(hallticket) || string.IsNullOrEmpty(dateofbirth))
            {
                return View();
            }
            else
            {
                string Decrypthallticket = Utility.Decrypt(hallticket?.Replace(" ", "+")!);
                string Decryptdob = Utility.Decrypt(dateofbirth?.Replace(" ", "+")!);

                ViewBag.hallticketnumber = Decrypthallticket; // pass to view
                ViewBag.dateofbirth = Decryptdob; // pass to view

                return View();
            }
        }

        [HttpPost]
        public async Task<IActionResult> GetCandidateDetails(string Hallticket, string DOB)
        {
            try
            {
                if (string.IsNullOrEmpty(Hallticket) || string.IsNullOrEmpty(DOB))
                {
                    return Json(new { success = false, message = "Please Enter required fields" });
                }
                if (string.IsNullOrWhiteSpace(DOB))
                {
                    return Json(new { success = false, message = "Date of Birth is required" });
                }

                var result = await _paymentservice.GetCandidateDetails(Hallticket, DOB);

                if (result != null)
                {
                    if (result.flag == "HALLTICKET_NO_EXISTS")
                    {
                        return Json(new
                        {
                            success = false,
                            message = "Payment already done for this hallticket number"
                        });

                    }
                    HttpContext.Session.SetObject("CandidateData", result);

                    return Json(new
                    {
                        success = true,
                        data = result
                    });
                }
                return Json(new
                {
                    status = false,
                    message = "No Records Found"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ValidateAndRedirect Method");

                return Json(new { success = false, message = "Server error" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> LoadFinalAmounts(PaymentAmountRequest request)
        {
            if (request == null)
            {
                return Json(new { success = false, message = "Invalid request" });
            }

            var result = await _paymentservice.CalculateFinalAmounts(request);

            if (result == null)
            {
                return Json(new { success = false, message = "Payment details not found" });
            }

            return Json(result);

        }
        
        [HttpPost]
        public async Task<IActionResult> InitiatePayment(string PayMode)
        {
            var response = await _paymentservice.InitiatePayment(PayMode);

            return Json(response);
        }


    }
}
