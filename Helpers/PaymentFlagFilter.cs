using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace PVNR_VETERINARY.Helpers
{
    public class PaymentFlagFilter :IActionFilter
    {
        public void OnActionExecuting(ActionExecutingContext context)
        {
            var flag = context.HttpContext.Request.Query["flag"].ToString();

            if (string.IsNullOrEmpty(flag))
            {
                context.Result = new RedirectToActionResult("HomePage_New", "Home", null);
                return;
            }

            string decryptedValue = Utility.Decrypt(flag.Replace(" ", "+"));

            if (decryptedValue != "PVNR_VETERINARY*2026PaymentVerify") //9b70DF4G5azxQrPHEkPNVkMDe/RxXxCQnehsUZlwjfE=  //"PVNR_VETERINARY*2026PaymentVerify"
            {
                context.Result = new RedirectToActionResult("HomePage_New", "Home", null);
            }
        }

        public void OnActionExecuted(ActionExecutedContext context) { }
    }
}
