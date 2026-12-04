using kt_system.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace kt_system.Pages.Users
{
    public class UserIndexModel : PageModel
    {
        private int _CompanyID => HttpContext.Session.GetInt32("CompanyID") ?? 0;
        private int _UserID => HttpContext.Session.GetInt32("UserID") ?? 0;
        private string _LoginName => HttpContext.Session.GetString("LoginName") ?? "";
        private string _UserRole => HttpContext.Session.GetString("UserRole") ?? "";
        private string _FullName => HttpContext.Session.GetString("FullName") ?? "";
        private int _CompanyID_stngSrvs => HttpContext.Session.GetInt32("CompanyID_stngSrvs") ?? 0;
        private string _CompanyName_stngSrvs => HttpContext.Session.GetString("DefaultCompanyName") ?? "";


        public int AllCount { get; set; }
        public int ActiveCount { get; set; }
        public int ResignedCount { get; set; }
        public int TerminatedCount { get; set; }
        public int OnHoldCount { get; set; }
        public int InActiveCount { get; set; }
        public int SuspendedCount { get; set; }
        public List<Dictionary<string, object>> users { get; set; } = new();
        public string? SearchText { get; set; }
        public string? Status { get; set; }

        public DataTable dtPerformance = new();



        private void LoadCounts()
        {
            AllCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID);
            ActiveCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID + " AND UserStatus='Active'");
            ResignedCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID + " AND UserStatus='Resigned'");
            TerminatedCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID + " AND UserStatus='Terminated'");
            OnHoldCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID + " AND UserStatus='OnHold'");
            InActiveCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID + " AND UserStatus='InActive'");
            SuspendedCount = DaoHelper.DCount("AS_Users", "CompanyID=" + _CompanyID + " AND UserStatus='Suspended'");
        }

        private void LoadPerformance()
        {
            string sql = $@"
                    SELECT
                        CreatedBy AS [User],
                        COUNT(*) AS TotalCases,

                        SUM(CASE WHEN Stage='Lead' THEN 1 ELSE 0 END) AS Lead,
                        SUM(CASE WHEN Stage='DDEQC' THEN 1 ELSE 0 END) AS DDEQC,
                        SUM(CASE WHEN Stage='OnProgress' THEN 1 ELSE 0 END) AS OnProgress,
                        SUM(CASE WHEN Stage='Approved' THEN 1 ELSE 0 END) AS Approved,
                        SUM(CASE WHEN Stage='Rejected' THEN 1 ELSE 0 END) AS Rejected,
                        SUM(CASE WHEN Stage='End' THEN 1 ELSE 0 END) AS [End],

                        SUM(
                            CASE
                                WHEN Stage NOT IN('Approved', 'Rejected', 'End')
                                THEN 1
                                ELSE 0
                            END
                        ) AS OpenCases,

                        CAST( 100.0 * SUM(CASE WHEN Stage = 'Approved' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS DECIMAL(5, 2)
                        ) AS ApprovalPct,

                        CAST(100.0 * SUM(CASE WHEN Stage = 'Rejected' THEN 1 ELSE 0 END) / NULLIF(COUNT(*), 0) AS DECIMAL(5, 2)
                        ) AS RejectPct

                        FROM AS_Entries WHERE CompanyID = {_CompanyID} GROUP BY CreatedBy ORDER BY TotalCases DESC";

                        dtPerformance = DaoHelper.GetDataTable(sql);
        }



        //OnGet start
        public void OnGet(string? statusPassed, string? searchText)
        {
            //**********************
            LoadCounts();
            LoadPerformance();

            if (string.IsNullOrEmpty(_LoginName))
            {
                HttpContext.Session.SetString("RequestingPage", "/users/userindex");
                Response.Redirect("/Index?login=1"); return;
            }

            AuditHelper.Log("users", "", "PageOpen", "pages/users/UserIndex", "", _LoginName, "PageOpen", HttpContext); //--log in AuditLog (LoginSuccess)------


            string sql;
            if (!SettingsService.GetBool("ListAllOnOpen"))
            {
                sql = $@"SELECT TOP 0 * FROM As_Users WHERE 1=1";
            }
            else
            {
                int pSize = Convert.ToInt16(SettingsService.Get("DefaultPageSize"));
                sql = "SELECT TOP " + pSize + " * FROM As_Users WHERE 1=1";
            }

            if (_UserRole == "SuperAdmin") sql = sql;
            if (_UserRole == "Admin") sql += $@" AND CompanyID= {_CompanyID}";
            if (_UserRole == "User") sql += $@" AND CompanyID= {_CompanyID} AND UserID= '{_UserID}'";
            if (!string.IsNullOrEmpty(statusPassed)) sql += $" AND UserStatus'= '{statusPassed}'";

            if (!string.IsNullOrEmpty(searchText))
            {
                sql += $@" AND (
                            FullName LIKE '%{searchText}%'
                            OR UserRole LIKE '%{searchText}%'
                            OR UserStatus LIKE '%{searchText}%'
                            OR UserManager LIKE '%{searchText}%'
                            OR UserID LIKE '%{searchText}%'
                        )";
            }
            sql += " ORDER BY CompanyID, FullName";
            users = DaoHelper.DList(sql);
            //RecFound = users.Count();




            //**********************
            //if (string.IsNullOrEmpty(statusPassed) && string.IsNullOrEmpty(searchText))
            //    if (SettingsService.GetBool("ListAllOnOpen"))
            //    {
            //        int pSize = Convert.ToInt16(SettingsService.Get("DefaultPageSize"));
            //        string sql2 = "SELECT TOP " + pSize + " * FROM As_Users WHERE CompanyId=" + _CompanyID;
            //        users = DaoHelper.DList(sql2);
            //        return;
            //    }
            //    else
            //    {
            //        return;
            //    }

            ////Search parameters
            ////Status= statusPassed;
            //SearchText = searchText;
            //string sql = "SELECT * FROM As_Users WHERE CompanyId=" + _CompanyID;

            //if (string.IsNullOrEmpty(statusPassed) && string.IsNullOrEmpty(searchText))
            //{
            //    //sql += " ORDER BY UserID DESC";
            //    //users = DaoHelper.DList(sql);

            //    ////users = new();
            //    //return;
            //}

            //if (!string.IsNullOrEmpty(statusPassed) && statusPassed != "All")
            //{
            //    sql += $" AND UserStatus='{statusPassed}'";
            //    users = DaoHelper.DList(sql);
            //}

            //if (!string.IsNullOrEmpty(searchText))
            //{
            //    sql += $@"
            //            AND (
            //                FullName LIKE '%{searchText}%'
            //                OR UserRole LIKE '%{searchText}%'
            //                OR UserStatus LIKE '%{searchText}%'
            //                OR UserManager LIKE '%{searchText}%'
            //                OR UserID LIKE '%{searchText}%'
            //)";
            //}

            //sql += " ORDER BY UserID DESC";

            //users = DaoHelper.DList(sql);
        }
    }
}

