using kt_system.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Data;

namespace kt_system.Pages.Admin
{

    public class SystemSettingsModel : PageModel
    {
        [BindProperty] public bool ListAllOnOpen { get; set; }
        [BindProperty] public int DefaultPageSize { get; set; }
        [BindProperty] public string CompanyName { get; set; } = "";
        [BindProperty] public string DefaultLoginName { get; set; } = "";
        [BindProperty]  public int DefaultCompanyId { get; set; }
        public List<SelectListItem> Companies { get; set; } = new();
        private string _LoginName => HttpContext.Session.GetString("LoginName") ?? "";


        public void OnGet()
        {
            ListAllOnOpen = SettingsService.GetBool("ListAllOnOpen");
            DefaultPageSize = Convert.ToInt32(SettingsService.Get("DefaultPageSize"));
            DefaultCompanyId = Convert.ToInt32(SettingsService.Get("DefaultCompanyID", "0"));
            DefaultLoginName = SettingsService.Get("DefaultLoginName");
            Companies = DaoHelper.GetCompanies();

            TempData["Debug"] = $"ListAllOnOpen={ListAllOnOpen}, PageSize ={DefaultPageSize},Company ={DefaultCompanyId}";
            AuditHelper.Log("SystemSettings", "", "PageOpen", "pages/Admin/SystemSettings", "", _LoginName, "PageOpen", HttpContext); //--log in AuditLog (LoginSuccess)------

        }

        public IActionResult OnPost()
        {
            SettingsService.SaveSetting("ListAllOnOpen",ListAllOnOpen.ToString());
            SettingsService.SaveSetting("DefaultPageSize",DefaultPageSize.ToString());
            SettingsService.SaveSetting("DefaultLoginName", DefaultLoginName.ToString());

            SettingsService.SaveSetting("DefaultCompanyId", DefaultCompanyId.ToString());
            SettingsService.SaveSetting("DefaultCompanyName", DaoHelper.DLookup("CompanyName", "AS_Companies", $"CompanyID = {DefaultCompanyId.ToString()}"));

            TempData["Message"] ="Settings saved successfully.";

            return RedirectToPage();
        }
    }
}