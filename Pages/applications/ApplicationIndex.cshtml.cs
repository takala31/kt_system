using kt_system.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Reflection;

namespace kt_system.Pages.Applications
{
    public class ApplicationIndexModel : PageModel
    {
        private int _CompanyID => HttpContext.Session.GetInt32("CompanyID") ?? 0;
        private int _UserID => HttpContext.Session.GetInt32("UserID") ?? 0;
        private string _LoginName => HttpContext.Session.GetString("LoginName") ?? "";
        private string _UserRole => HttpContext.Session.GetString("UserRole") ?? "";
        private string _FullName => HttpContext.Session.GetString("FullName") ?? "";
        private int _CompanyID_stngSrvs => HttpContext.Session.GetInt32("CompanyID_stngSrvs") ?? 0;
        private string _CompanyName_stngSrvs => HttpContext.Session.GetString("DefaultCompanyName") ?? "";



        public int AllCount { get; set; }
        public int LeadCount { get; set; }
        public int OnProgressCount { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int DDEQCCount { get; set; }
        public int EndCount { get; set; }
        public List<Dictionary<string, object>> Apps { get; set; } = new();
        public string? SearchText { get; set; }
        public string? Stage { get; set; }
        public int RecFound { get; set; }




        private void LoadCounts()
        {
            //string _UserRole = HttpContext.Session.GetString("UserRole");
            //string _LoginName = HttpContext.Session.GetString("LoginName");
            //int _CompanyId = HttpContext.Session.GetInt32("CompanyID") ?? 0;

            if (_UserRole == "User")
            {
                AllCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND CreatedBy='{_LoginName}'");
                LeadCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='Lead' AND CreatedBy='{_LoginName}'");
                OnProgressCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='OnProgress' AND CreatedBy='{_LoginName}'");
                ApprovedCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='Approved' AND CreatedBy='{_LoginName}'");
                RejectedCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='Rejected' AND CreatedBy='{_LoginName}'");
                DDEQCCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='DDEQC' AND CreatedBy='{_LoginName}'");
                EndCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='End' AND CreatedBy='{_LoginName}'");

            }
            else if (_UserRole == "Admin" || _UserRole == "Supervisor")
            {
                AllCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID}");
                LeadCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='Lead'");
                OnProgressCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='OnProgress'");
                ApprovedCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='Approved'");
                RejectedCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='Rejected'");
                DDEQCCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='DDEQC'");
                EndCount = DaoHelper.DCount("AS_Entries", $"CompanyID={_CompanyID} AND Stage='End'");
            }
        }

        //OnGet start
        public void OnGet(string? stagePassed, string? searchText)
        {

            LoadCounts();

            if (string.IsNullOrEmpty(_LoginName))
            {
                HttpContext.Session.SetString("RequestingPage", "/Applications/ApplicationIndex");
                Response.Redirect("/Index?login=1"); return;
            }

            AuditHelper.Log("applications", "", "PageOpen", "pages/applications/ApplicationIndex", "", _LoginName, "PageOpen", HttpContext); //--log in AuditLog (LoginSuccess)------


            string sql;
            if (!SettingsService.GetBool("ListAllOnOpen"))
            {
                sql = $@"SELECT TOP 0 * FROM AS_Entries WHERE 1=1";
            }
            else
            {
                int pSize = Convert.ToInt16(SettingsService.Get("DefaultPageSize"));
                sql = "SELECT TOP " + pSize + " * FROM AS_Entries WHERE 1=1";
            }

            if (_UserRole == "SuperAdmin") sql = sql;
            if (_UserRole == "Admin") sql += $@" AND CompanyID= {_CompanyID}";
            if (_UserRole == "User") sql += $@" AND CompanyID= {_CompanyID} AND CreatedBy = '{_LoginName}'";
            if (!string.IsNullOrEmpty(stagePassed)) sql += $" AND Stage'= '{stagePassed}'";

            if (!string.IsNullOrEmpty(searchText))
                {
                    sql += $@" AND (
                        FirstName LIKE '%{searchText}%'
                        OR MiddleName LIKE '%{searchText}%'
                        OR LastName LIKE '%{searchText}%'
                        OR CONCAT(FirstName,' ',MiddleName,' ',LastName) LIKE '%{searchText}%'
                        OR AraName LIKE '%{searchText}%'
                        OR AppID_usr LIKE '%{searchText}%'
                        OR Employer LIKE '%{searchText}%'
                        OR Nationality LIKE '%{searchText}%'
                        OR Nationality LIKE '%{searchText}%'
                        OR CreatedBy LIKE '%{searchText}%'
                        OR Stage LIKE '%{searchText}%'
                        )";
                }
            sql += " ORDER BY AppID DESC";
            Apps = DaoHelper.DList(sql);
            RecFound = Apps.Count();

            /*
            if (string.IsNullOrEmpty(stagePassed) && string.IsNullOrEmpty(searchText))
                if (SettingsService.GetBool("ListAllOnOpen"))
                {
                    int pSize = Convert.ToInt16(SettingsService.Get("DefaultPageSize"));
                    string sql2 = "SELECT TOP " + pSize + " * FROM AS_Entries WHERE 1=1";
                    Apps = DaoHelper.DList(sql2);
                    return;
                }
                else
                {
                    return;
                }


            //Search parameters
            Stage = stagePassed;
            SearchText = searchText;
            if (string.IsNullOrEmpty(stagePassed) && string.IsNullOrEmpty(searchText))
            {
                sql += " ORDER BY AppID DESC";
                Apps = new();
                Apps = DaoHelper.DList(sql);
                return;
            }

            if (!string.IsNullOrEmpty(stagePassed) && stagePassed != "All")
            {
                sql += $" AND Stage='{stagePassed}'";
            }

            if (!string.IsNullOrEmpty(searchText))
            {
                sql += $@"
                        AND (
                            FirstName LIKE '%{searchText}%'
                            OR MiddleName LIKE '%{searchText}%'
                            OR LastName LIKE '%{searchText}%'
                            OR CONCAT(FirstName,' ',MiddleName,' ',LastName) LIKE '%{searchText}%'
                            OR AraName LIKE '%{searchText}%'
                            OR AppID_usr LIKE '%{searchText}%'
                            OR Employer LIKE '%{searchText}%'
                            OR Nationality LIKE '%{searchText}%'
                            OR Nationality LIKE '%{searchText}%'
                            OR CreatedBy LIKE '%{searchText}%'
                            OR Stage LIKE '%{searchText}%'
            )";
            }

            sql += " ORDER BY AppID DESC";

            Apps = DaoHelper.DList(sql);
            RecFound = Apps.Count();             
            */

        }
    }
}

