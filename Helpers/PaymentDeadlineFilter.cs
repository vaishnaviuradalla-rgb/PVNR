using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Globalization;

namespace PVNR_VETERINARY.Helpers
{
    public class PaymentDeadlineFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            //DateTime lastDate = DateTime.ParseExact("31/05/2026 5:00 PM","dd/MM/yyyy h:mm tt",CultureInfo.InvariantCulture);
            DateTime startDate = DateTime.ParseExact("30/04/2026", "dd/MM/yyyy",
                CultureInfo.InvariantCulture);
            DateTime lastDate = DateTime.ParseExact("31/07/2026", "dd/MM/yyyy",
                CultureInfo.InvariantCulture);

            DateTime today = DateTime.Today;

            if (today < startDate || today > lastDate)
            {
                var controller = (Controller)context.Controller;
                controller.TempData["Error"] = "Last date for payment is completed";

                context.Result = new RedirectToActionResult("HomePage", "Home", null);
                return;
            }
            base.OnActionExecuting(context);

        }
    }

}



#region commented region
//DateTime startdate = DateTime.ParseExact("25/04/2026", "dd/MM/yyyy", CultureInfo.InvariantCulture);
//DateTime lastdate = DateTime.ParseExact("27/04/2026", "dd/MM/yyyy", CultureInfo.InvariantCulture);

//if (DateTime.Today < startdate || DateTime.Today > lastdate)
//{
//    TempData["ErrorMessage"] = "Payment is not allowed at this time";
//    return RedirectToAction("HomePage_New", "Home");
//}

///context.Result = new RedirectToActionResult("HomePage_New", "Home", null);
#endregion