using kt_system.Helpers;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace kt_system.Pages.Users
{
    public class UserPageModel : PageModel
    {
        string cs;

        public UserPageModel(IConfiguration config)
        {
            cs = config.GetConnectionString("DefaultConnection");
        }

        // form fields
        [BindProperty] public int UserID { get; set; }
        [BindProperty] public int CompanyId { get; set; }
        [BindProperty] public string LoginName { get; set; }
        [BindProperty] public string Password { get; set; }
        [BindProperty] public string FullName { get; set; }
        [BindProperty] public string UserRole { get; set; }
        [BindProperty] public string UserManager { get; set; }
        [BindProperty] public string Email { get; set; }
        [BindProperty] public string UserStatus { get; set; }
        [BindProperty] public string Remarks { get; set; }        
        public List<string> Managers { get; set; } = new List<string>();
        public List<Dictionary<string, object>> drpPropertyStatus { get; set; } = new();
        public string Message { get; set; }
        public List<string> drpUserRoles { get; set; } = new();
        public List<string> drpUserStatus { get; set; } = new();
        public List<SelectListItem> drpCompanies { get; set; } = new();



        public void OnGet(int? id)
        {
            LoadManagers();
            LoadDropDowns();
            

            if (id == null)
                {
                CompanyId = Convert.ToInt32(SettingsService.Get("DefaultCompanyID"));

                return;
                }


            // Esle if Existing User
            UserID = id.Value;

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM AS_Users WHERE UserID = @id", con);
                cmd.Parameters.AddWithValue("@id", UserID);
                SqlDataReader r = cmd.ExecuteReader();

                if (r.Read())
                {
                    CompanyId= Convert.ToInt32(r["CompanyId"]);
                    LoginName = r["LoginName"].ToString();
                    FullName = r["FullName"].ToString();
                    UserRole = r["UserRole"].ToString();
                    UserManager = r["UserManager"].ToString();
                    Email = r["Email"].ToString();
                    UserStatus = r["UserStatus"].ToString();
                    Remarks = r["Remarks"].ToString();
                }
            }
        }

        public IActionResult OnPost()
        {
            LoadManagers();

            // simple checks
            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(UserRole) || CompanyId<=0)
            {
                Message = "User Name / Company ID and Role are required.";
                return Page();
            }

            if (UserID == 0 && string.IsNullOrWhiteSpace(Password))
            {
                Message = "Password is required for a new user.";
                return Page();
            }

            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();

                // check duplicate user name
                //SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM AS_Users WHERE LoginName = @u AND UserID <> @id", con);
                //chk.Parameters.AddWithValue("@u", LoginName);
                //chk.Parameters.AddWithValue("@id", UserID);
                //if ((int)chk.ExecuteScalar() > 0)
                //{
                //    Message = "This user name already exists.";
                //    return Page();
                //}

                string me = User.Identity.Name ?? "system";
                SqlCommand cmd;

                if (UserID == 0)   // new user
                {
                    cmd = new SqlCommand(@"INSERT INTO AS_Users
                        (CompanyId, LoginName, PasswordHash, FullName, UserManager, UserRole, Email, UserStatus, Remarks, CreatedBy)
                        VALUES
                        (@CompanyId, @LoginName, @Hash, @FullName, @Manager, @Role, @Email, @Status, @Remarks, @CreatedBy)", con);

                        cmd.Parameters.AddWithValue("@CompanyId", CompanyId);
                        //cmd.Parameters.AddWithValue("@LoginName","TMP_" + Guid.NewGuid().ToString("N"));   
                        cmd.Parameters.AddWithValue("@LoginName", "TMP_" + DateTime.Now.Ticks);
                        cmd.Parameters.AddWithValue("@Hash", HashPassword(Password));
                        cmd.Parameters.AddWithValue("@PasswordHash", Password);
                        cmd.Parameters.AddWithValue("@FullName", FullName);
                        cmd.Parameters.AddWithValue("@Manager", UserManager ?? "");
                        cmd.Parameters.AddWithValue("@Role", UserRole);
                        cmd.Parameters.AddWithValue("@Email", Email ?? "");
                        cmd.Parameters.AddWithValue("@Status", UserStatus);
                        cmd.Parameters.AddWithValue("@Remarks", Remarks ?? "");
                        cmd.Parameters.AddWithValue("@CreatedBy", me);

                        cmd.ExecuteNonQuery();

                        //Create unique LoginName KT_001
                        int _UserID = DaoHelper.DMaxInt("UserID", "AS_Users", "1=1");
                        string _LoginName = $"{DaoHelper.GetInitials(FullName)}{_UserID:000}";
                        DaoHelper.DExecute($"UPDATE AS_Users SET LoginName = '{_LoginName}' WHERE UserID = {_UserID}");
                        UserID = DaoHelper.DMaxInt("UserID", "AS_Users", "1=1");

                }
                else               // edit user
                {
                    cmd = new SqlCommand(@"UPDATE AS_Users SET
                        CompanyId = @CompanyId,
                        PasswordHash = @PasswordHash, FullName = @FullName, UserManager = @Manager,
                        UserRole = @Role, Email = @Email, UserStatus = @Status, Remarks = @Remarks,
                        LastUpdatedBy = @LastUpdatedBy, LastUpdatedOn = GETDATE()
                        WHERE UserID = @id", con);

                        cmd.Parameters.AddWithValue("@id", UserID);
                        cmd.Parameters.AddWithValue("@CompanyId", CompanyId);
                        cmd.Parameters.AddWithValue("@PasswordHash", Password);
                        cmd.Parameters.AddWithValue("@FullName", FullName);
                        cmd.Parameters.AddWithValue("@Manager", UserManager ?? "");
                        cmd.Parameters.AddWithValue("@Role", UserRole);
                        cmd.Parameters.AddWithValue("@Email", Email ?? "");
                        cmd.Parameters.AddWithValue("@Status", UserStatus);
                        cmd.Parameters.AddWithValue("@Remarks", Remarks ?? "");
                        cmd.Parameters.AddWithValue("@LastUpdatedBy", me);

                        cmd.ExecuteNonQuery();
                }
            }
            //return RedirectToPage("UserIndex");
            //return RedirectToPage();
            Message = "User saved successfully.";
            return RedirectToPage(new { id = UserID });
        }






        string HashPassword(string password)
        {
            PasswordHasher<string> hasher = new PasswordHasher<string>();
            return hasher.HashPassword("user", password);
        }


        void LoadManagers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT LoginName FROM AS_Users WHERE UserRole IN ('Supervisor', 'Admin') ORDER BY LoginName", con);
                SqlDataReader r = cmd.ExecuteReader();
                while (r.Read())
                {
                    Managers.Add(r["LoginName"].ToString());
                }
            }
        }


        void LoadDropDowns()
        {
            drpUserRoles = DaoHelper.GetCodes("UserRole");
            drpUserStatus = DaoHelper.GetCodes("UserStatus");
            drpCompanies = DaoHelper.GetCompanies();
        }

    }
}

