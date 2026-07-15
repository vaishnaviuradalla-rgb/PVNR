using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Helpers;
using PVNR_VETERINARY.Models;
using PVNR_VETERINARY.Repos;

namespace PVNR_VETERINARY.Controllers
{
    [PaymentDeadlineFilter]
    public class PaymentSuccessController : Controller
    {
        
        private readonly IPaymentRepo _repo;
        private readonly ILogger<PaymentSuccessController> _logger;

        public PaymentSuccessController(IPaymentRepo repo, ILogger<PaymentSuccessController> logger)
        {
            _repo = repo;
            _logger = logger;
           
        }

      
        public async Task<IActionResult> SuccessPage(string PaymentRefId)
        {
            if (string.IsNullOrEmpty(PaymentRefId))
                return RedirectToAction("Failure", "FailurePage", new { PaymentRefId = "" });
            try
            {
                
                var refId = Utility.Decrypt(PaymentRefId?.Replace(" ", "+")!);

                _logger.LogInformation("Payment Success initiated for RefId: {RefId}", refId);


                var parts = refId.Split('|');

                string paymentId = parts[0];
                string type = parts.Length > 1 ? parts[1] : "";

                //  Get Payment Details
                var details = await _repo.PAYMENT_GETBY_PAYMENT_ID(paymentId); //PAYMENT_REF


                if (details == null)
                    return View("Error");

                var model = new PaymentGetbyPaymentIdDto
                {
                    PaymentId = details.PAYMENT_ID,
                    CandidateName = details.CAND_NAME,
                    HallTicketNo = details.EAPCET_HALL_TIC_NO ?? details.CET_HALL_TIC_NO,
                    PaymentRefNo = details.PAYMENT_REF,
                    MobileNo = details.MOBILE_NO,
                    TotalAmount = details.TOTAL_PAYMENT,
                    //ShowProceed = paymentId.StartsWith("PV6"), // || paymentId.StartsWith("PA6")
                    //ShowKeyObj = !paymentId.StartsWith("CT6") && !paymentId.StartsWith("PA6")
                };

                HttpContext.Session.Remove("CandidateData");

                return View(model);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Payment Success");

                return View("Error");
            }
        }

      
    }
}

