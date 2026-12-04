using kt_system.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using kt_system.Helpers;

namespace kt_system.Pages.Account
{
    public class LogoutModel : PageModel
    {
        public IActionResult OnGet()
        {
            AuditHelper.Log("Logout", HttpContext.Session.GetInt32("UserID")?.ToString() ?? "0", "Logout", "", "", HttpContext.Session.GetString("LoginName") ?? "", "Logout", HttpContext);
            HttpContext.Session.Clear();
            return Redirect("/Index?login=1");

            //RedirectToPage("/Welcome", new { login = 1 })
            //RedirectToPage("/Account/Login");
        }
    }
}


