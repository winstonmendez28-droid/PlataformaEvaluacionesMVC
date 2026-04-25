using System.Web.Mvc;

public class SessionAuthorize : ActionFilterAttribute
{
    public override void OnActionExecuting(ActionExecutingContext filterContext)
    {
        var session = filterContext.HttpContext.Session;

        // Si NO hay sesión → redirigir al login
        if (session["Usuario"] == null)
        {
            // PERO si la acción tiene AllowAnonymous → NO redirigir
            var skip = filterContext.ActionDescriptor
                                    .IsDefined(typeof(AllowAnonymousAttribute), true)
                      || filterContext.ActionDescriptor.ControllerDescriptor
                                    .IsDefined(typeof(AllowAnonymousAttribute), true);

            if (!skip)
            {
                filterContext.Result = new RedirectResult("~/Home/Login");
            }
        }

        base.OnActionExecuting(filterContext);
    }
}