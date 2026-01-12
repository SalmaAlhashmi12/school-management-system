using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace SchoolWebsite.Controllers
{
    public class BaseController : Controller
    {
        protected string? CurrentUserId => HttpContext.Session.GetString("UserId");
        protected string? CurrentUserName => HttpContext.Session.GetString("UserName");
        protected string? CurrentUserRole => HttpContext.Session.GetString("UserRole");

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (string.IsNullOrEmpty(CurrentUserId))
            {
                context.Result = RedirectToAction("Login", "Account");
                return;
            }

            ViewBag.CurrentUserName = CurrentUserName;
            ViewBag.CurrentUserRole = CurrentUserRole;
            base.OnActionExecuting(context);
        }
    }

    public class TeacherAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userRole = context.HttpContext.Session.GetString("UserRole");
            if (userRole != "Teacher")
            {
                context.Result = new ForbidResult();
                return;
            }
            base.OnActionExecuting(context);
        }
    }

    public class StudentAuthorizeAttribute : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userRole = context.HttpContext.Session.GetString("UserRole");
            if (userRole != "Student")
            {
                context.Result = new ForbidResult();
                return;
            }
            base.OnActionExecuting(context);
        }
    }
}