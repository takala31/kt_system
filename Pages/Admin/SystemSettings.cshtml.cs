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
        [BindProperty]  public int DefaultCompanyId { get; set; }
        public List<SelectListItem> Companies { get; set; } = new();

        public void OnGet()
        {
            ListAllOnOpen = SettingsService.GetBool("ListAllOnOpen");
            DefaultPageSize = Convert.ToInt32(SettingsService.Get("DefaultPageSize"));
            DefaultCompanyId = Convert.ToInt32(SettingsService.Get("DefaultCompanyID", "0"));
            Companies = DaoHelper.GetCompanies();

            TempData["Debug"] = $"ListAllOnOpen={ListAllOnOpen}, PageSize ={DefaultPageSize},Company ={DefaultCompanyId}";
        }

        public IActionResult OnPost()
        {
            SettingsService.SaveSetting("ListAllOnOpen",ListAllOnOpen.ToString());
            SettingsService.SaveSetting("DefaultPageSize",DefaultPageSize.ToString());

            SettingsService.SaveSetting("DefaultCompanyId", DefaultCompanyId.ToString());
            SettingsService.SaveSetting("DefaultCompanyName", DaoHelper.DLookup("CompanyName", "AS_Companies", $"CompanyID = {DefaultCompanyId.ToString()}"));

            TempData["Message"] ="Settings saved successfully.";

            return RedirectToPage();
        }
    }
}