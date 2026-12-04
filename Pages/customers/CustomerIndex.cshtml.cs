using kt_system.Helpers;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;

namespace kt_system.Pages.Customers
{
    public class CustomerIndexModel : PageModel
    {
        private int _CompanyID => HttpContext.Session.GetInt32("CompanyID") ?? 0;
        private int _UserID => HttpContext.Session.GetInt32("UserID") ?? 0;
        private string _LoginName => HttpContext.Session.GetString("LoginName") ?? "";
        private string _UserRole => HttpContext.Session.GetString("UserRole") ?? "";
        private string _FullName => HttpContext.Session.GetString("FullName") ?? "";
        private int _CompanyID_stngSrvs => HttpContext.Session.GetInt32("CompanyID_stngSrvs") ?? 0;
        private string _CompanyName_stngSrvs => HttpContext.Session.GetString("DefaultCompanyName") ?? "";


        public List<Dictionary<string, object>> Customers { get; set; }= new();
        public int AllCount { get; set; }
        public int activeCount { get; set; }
        public int inactiveCount { get; set; }
        public int advocateCount { get; set; }
        public int qualifiedCount { get; set; }
        public int repeat_customerCount { get; set; }
        public int prospectCount { get; set; }
        public List<Dictionary<string, object>> Apps { get; set; } = new();

        public string? SearchText { get; set; }
        public string? statusPassed2 { get; set; }

        private void LoadCounts()
        {
            AllCount = DaoHelper.DCount("AS_Customers", $"CompanyID = {_CompanyID}");
            activeCount = DaoHelper.DCount("AS_Customers", $"CompanyID= {_CompanyID} AND CustomerStatus='active'");
            inactiveCount = DaoHelper.DCount("AS_Customers", $"CompanyID= {_CompanyID} AND CustomerStatus='inactive'");
            advocateCount = DaoHelper.DCount("AS_Customers", $"CompanyID= {_CompanyID} AND CustomerStatus='advocate'");
            qualifiedCount = DaoHelper.DCount("AS_Customers", $"CompanyID= {_CompanyID} AND CustomerStatus='qualified'");
            repeat_customerCount = DaoHelper.DCount("AS_Customers", $"CompanyID= {_CompanyID} AND CustomerStatus='repeat_customer'");
            prospectCount = DaoHelper.DCount("AS_Customers", $"CompanyID= {_CompanyID} AND CustomerStatus='prospect'");
        }

        private void LoadList()
        {
            int pSize = Convert.ToInt16(SettingsService.Get("DefaultPageSize")); 
            string sql = "SELECT TOP " + pSize +  " * FROM AS_Customers WHERE 1=1";            
            Customers = DaoHelper.DList(sql);
        }


        //public void OnGet()
        public void OnGet(string? statusPassed, string? searchText)
        {
            if (string.IsNullOrEmpty(_LoginName))
            {
                HttpContext.Session.SetString("RequestingPage", "/customers/CustomerIndex");
                Response.Redirect("/Index?login=1"); return;
            }

            AuditHelper.Log("customers", "", "PageOpen", "pages/customers/CustomerIndex", "", _LoginName, "PageOpen", HttpContext); //--log in AuditLog (LoginSuccess)------
            LoadCounts();

            string sql;
            if (!SettingsService.GetBool("ListAllOnOpen"))
            {
                sql = $@"SELECT TOP 0 * FROM AS_Customers WHERE 1=1";
            }
            else
            {
                int pSize = Convert.ToInt16(SettingsService.Get("DefaultPageSize"));
                sql = "SELECT TOP " + pSize + " * FROM AS_Customers WHERE 1=1";
            }

            if (_UserRole == "SuperAdmin") sql = sql;
            if (_UserRole == "Admin" || _UserRole == "User") sql += $@" AND CompanyID= {_CompanyID}";
            if (!string.IsNullOrEmpty(statusPassed)) sql += $" AND CustomerStatus'= '{statusPassed}'";

            if (!string.IsNullOrEmpty(searchText))
            {
                sql += $@" AND (
                            FirstName LIKE '%{searchText}%'
                            OR MiddleName LIKE '%{searchText}%'
                            OR LastName LIKE '%{searchText}%'
                            OR CONCAT(FirstName,' ',MiddleName,' ',LastName) LIKE '%{searchText}%'
                            OR AraName LIKE '%{searchText}%'
                            OR EmiratesID LIKE '%{searchText}%'
                            OR PassportNumber LIKE '%{searchText}%'
                            OR Nationality LIKE '%{searchText}%'
                            OR Remarks LIKE '%{searchText}%'
                        )";
            }
            sql += " ORDER BY CompanyID, FirstName";
            Customers = DaoHelper.DList(sql);
            //RecFound = Customers.Count();

        }
    }
}