using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Repos;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace PVNR_VETERINARY.Controllers
{
    public class PrintReceiptController : Controller
    {
        private readonly ILogger<PrintReceiptController> _logger;
        private readonly IPaymentRepo _repo;
        public PrintReceiptController(ILogger<PrintReceiptController> logger, IPaymentRepo repo)
        {
            _logger = logger;
            _repo = repo;
        }

        public IActionResult PrintReceipt(string PaymentRefId)  //PaymentRefId
        {
          
            if (string.IsNullOrEmpty(PaymentRefId))
            {
                return View();
            }
            else
            {
                string DecryptReferenceId = Utility.Decrypt(PaymentRefId?.Replace(" ", "+")!);

                ViewBag.PaymentRefId = DecryptReferenceId; // pass to view

                return View();
            }
        }


        [HttpPost]
        public async Task<IActionResult> ValidateAndRedirect(string paymentRefNumber)
        {
            try
            {
                //  Backend validation
                if (string.IsNullOrWhiteSpace(paymentRefNumber))
                {
                    return Json(new { success = false, message = "Payment Ref ID is required" });
                }

                if (paymentRefNumber.Length != 12)
                {
                    return Json(new { success = false, message = "Please Enter Valid Payment Reference Number" });
                }


                var data = await _repo.GetCandidateDetails(paymentRefNumber);

                if (data == null || !data.Any())
                {
                    return Json(new
                    {
                        success = false,
                        message = "Invalid Payment Reference ID"
                    });
                }

                //  Encrypt
                var encrypted = Utility.Encrypt(paymentRefNumber);

                var url = Url.Action("ReceiptPage", "PrintReceipt",
                            new { PaymentrefId = encrypted },
                            Request.Scheme);

                return Json(new { success = true, redirectUrl = url });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ValidateAndRedirect");

                return Json(new { success = false, message = "Server error" });
            }
        }

        public async Task<IActionResult> ReceiptPage(string PaymentrefId)
        {
            if (string.IsNullOrEmpty(PaymentrefId))
                return RedirectToAction("PrintReceipt");

            var refId = Utility.Decrypt(PaymentrefId?.Replace(" ", "+")!);

            var data = await _repo.GetCandidateDetails(refId);

            if (data == null || !data.Any())
            {
                TempData["Error"] = "No Records found with this Payment Id";
                return RedirectToAction("PrintReceipt");
            }

            return View(data.First());
        }
    }
}
