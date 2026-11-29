using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using kt_system.Helpers;

namespace kt_system.Pages.Admin
{

    public class SystemSettingsModel : PageModel
    {
        [BindProperty] public bool ListAllOnOpen { get; set; }
        [BindProperty] public int DefaultPageSize { get; set; }
        [BindProperty] public string CompanyName { get; set; } = "";

        public void OnGet()
        {
            ListAllOnOpen = SettingsService.GetBool("ListAllOnOpen");
            DefaultPageSize = Convert.ToInt32(SettingsService.Get("DefaultPageSize"));
            CompanyName = SettingsService.Get("CompanyName");


            TempData["Debug"] = $"ListAllOnOpen={ListAllOnOpen}, PageSize ={DefaultPageSize},Company ={CompanyName}";
            Console.WriteLine("ListAllOnOpen = " + ListAllOnOpen);
            Console.WriteLine("PageSize = " + DefaultPageSize);
            Console.WriteLine("CompanyName = " + CompanyName);
        }

        public IActionResult OnPost()
        {
            SettingsService.SaveSetting("ListAllOnOpen",ListAllOnOpen.ToString());
            SettingsService.SaveSetting("DefaultPageSize",DefaultPageSize.ToString());
            SettingsService.SaveSetting("CompanyName",CompanyName);

            TempData["Message"] ="Settings saved successfully.";

            return RedirectToPage();
        }
    }
}