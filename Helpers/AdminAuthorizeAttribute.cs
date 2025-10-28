using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace InventoryManagementSystem.Helpers
{
    public class AdminAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var loggedIn = context.HttpContext.Session.GetString("AdminLoggedIn");
            if (string.IsNullOrEmpty(loggedIn))
            {
                context.Result = new RedirectToActionResult("Login", "Admin", null);
            }
        }
    }
}
