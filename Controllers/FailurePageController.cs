using Microsoft.AspNetCore.Mvc;
using PVNR_VETERINARY.Models;

namespace PVNR_VETERINARY.Controllers
{
    public class FailurePageController : Controller
    {
        private readonly ILogger<FailurePageController> _logger;

        public FailurePageController(ILogger<FailurePageController> logger)
        {
            _logger = logger;
        }
       
        public IActionResult Failure(string PaymentRefId, string errorMessage = null!)
        {
            try
            {
                var refId = string.IsNullOrEmpty(PaymentRefId)
                    ? null
                    : Helpers.Utility.Decrypt(PaymentRefId.Replace(" ", "+"));

                var model = new PaymentFailureViewModel
                {
                    ReferenceId = refId!,
                    ErrorMessage = errorMessage ?? "Payment failed or cancelled."
                };

                _logger.LogWarning("Payment Failed for RefId: {RefId}, Reason: {Reason}",
                    refId, model.ErrorMessage);

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in FailurePage");
                return View("Error");
            }
        }
    }
}


