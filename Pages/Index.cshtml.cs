using kt_system.Helpers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace kt_system.Pages
{
    public class IndexModel : PageModel
    {
        private int _UserID => HttpContext.Session.GetInt32("UserID") ?? 0;
        private string _LoginName => HttpContext.Session.GetString("LoginName") ?? "";
        private string _UserRole => HttpContext.Session.GetString("UserRole") ?? "";
        private string _FullName => HttpContext.Session.GetString("FullName") ?? "";
        private int _CompanyID => HttpContext.Session.GetInt32("CompanyID") ?? 0;
        private string _CompanyName => HttpContext.Session.GetString("CompanyName") ?? "";

        private readonly ILogger<IndexModel> _logger;
        [BindProperty]public string LoginName { get; set; } = "";
        [BindProperty]public string Password { get; set; } = "";
        public IndexModel(ILogger<IndexModel> logger)
        {
            _logger = logger;
        }

        public IActionResult OnPost()
        {
            SettingsService.Load();
            string status = DaoHelper.DLookup("UserStatus","As_Users", "LoginName='" + LoginName + "'");

            if (string.IsNullOrEmpty(status))
            {
                TempData["alertColor"] = "danger";
                TempData["alertMessage"] = "Invalid Username";
                AuditHelper.Log("Login", "", "LoginFailed-Invalid Username", "", "", LoginName, "Login", HttpContext); //--log in AuditLog (LoginSuccess)------
                return Page();
            }

            if (status != "Active")
            {
                TempData["alertColor"] = "danger";
                TempData["alertMessage"] = "User not active : " + status;
                AuditHelper.Log("Login", "", "LoginFailed-User not active", "", "", LoginName, "Login", HttpContext); //--log in AuditLog (LoginSuccess)------
                return Page();
            }

            string loginUser = DaoHelper.DLookup("LoginName", "As_Users", "LoginName='" + LoginName + "' AND PasswordHash='" + Password +"'");

            if (string.IsNullOrEmpty(loginUser))
            {
                TempData["alertColor"] = "danger";
                TempData["alertMessage"] = "Wrong Password";
                AuditHelper.Log("Login", "", "LoginFailed-Wrong Password", "", "", LoginName, "Login", HttpContext); //--log in AuditLog (LoginSuccess)------
                return Page();
            }

            // Login success
            string sql = $@"SELECT * FROM AS_Users  WHERE LoginName = '{LoginName}' AND PasswordHash = '{Password}' AND UserStatus = 'Active' ";
            DataTable dt = DaoHelper.GetDataTable(sql);
            if (dt.Rows.Count == 0)
            {
                TempData["alertColor"] = "danger";
                TempData["alertMessage"] = "Invalid Username or Password.";                
                AuditHelper.Log("Login", "", "LoginFailed-Invalid Username or Password", "", "", LoginName, "Login", HttpContext); //--log in AuditLog (LoginSuccess)------

                return Page();
            }

            DataRow r = dt.Rows[0];
            HttpContext.Session.SetInt32("UserID", Convert.ToInt32(r["UserID"])); 
            HttpContext.Session.SetString("LoginName", r["LoginName"].ToString());
            HttpContext.Session.SetString("UserRole", r["UserRole"].ToString());
            HttpContext.Session.SetString("FullName", r["FullName"].ToString());

            HttpContext.Session.SetInt32("CompanyID",Convert.ToInt32(r["CompanyID"]));
            HttpContext.Session.SetString("CompanyName", DaoHelper.DLookup("CompanyName", "AS_Companies", $"CompanyID = {Convert.ToInt32(r["CompanyID"])}"));
            HttpContext.Session.SetInt32("CompanyID_stngSrvs", Convert.ToInt32(SettingsService.Get("DefaultCompanyID")));
            HttpContext.Session.SetString("CompanyName_stngSrvs", SettingsService.Get("DefaultCompanyName"));
                        
            if (r["UserRole"].ToString() != "SuperAdmin") 
            { 
                if (Convert.ToInt32(SettingsService.Get("DefaultCompanyID")) != Convert.ToInt32(r["CompanyID"]))
                {
                    TempData["alertColor"] = "danger";
                    TempData["alertMessage"] = "Take care!! Allowed users only from company : " + SettingsService.Get("DefaultCompanyName") + " (" + SettingsService.Get("DefaultCompanyID") + ")";
                    //return Page();
                }
            }

            AuditHelper.Log("Login", r["UserID"].ToString(),"LoginSuccess","","",LoginName,"Login",HttpContext); //--log in AuditLog (LoginSuccess)------


            string RequestingPage = HttpContext.Session.GetString("RequestingPage")?? "";
            return RedirectToPage(RequestingPage);
        }

        public void OnGet()
        {
            //AuditHelper.Log("Login", "", "PageOpen", "pages/Index", "", LoginName, "PageOpen", HttpContext); //--log in AuditLog (LoginSuccess)------
            //HttpContext.Session.SetString("UserName", "any thing for temp login!!");
        }

    }
}
