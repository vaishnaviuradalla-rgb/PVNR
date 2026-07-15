using Microsoft.AspNetCore.Mvc.Filters;

namespace PVNR_VETERINARY.Filters
{
    public class ClearWebOptionsSessionAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var controller =
                context.RouteData.Values["controller"]?.ToString();

            if (!string.Equals(controller, "WebOptions",
                StringComparison.OrdinalIgnoreCase))
            {
                context.HttpContext.Session.Remove("OTPVerified");
                context.HttpContext.Session.Remove("WebOptionsData");
                context.HttpContext.Session.Remove("CandidateData");
                context.HttpContext.Session.Remove("HallTicketNumber");
                context.HttpContext.Session.Remove("CandidateName");
                context.HttpContext.Session.Remove("MobileNumber");
            }

            base.OnActionExecuting(context);
        }
    }
}
