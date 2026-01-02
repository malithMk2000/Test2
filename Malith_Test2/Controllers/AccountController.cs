using Malith_Test2.DAL.Implementation.Account;
using Malith_Test2.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Malith_Test2.DAL.Models.Employee;

namespace Malith_Test2.Controllers
{
    public class AccountController : Controller
    {
        private readonly AccountRepository _repository = new AccountRepository();
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public JsonResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return Json(new { success = false, message = "Username and password are required." });
            }

            // 1️⃣ Check Admin first
            Admin admin = _repository.GetAdminByCredentials(username, password);

            if (admin != null)
            {
                Session["UserId"] = admin.AdminId;
                Session["UserName"] = admin.Name;
                Session["UserRole"] = "Admin";

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("AdminDashboard", "Admin")
                });
            }

            // 2️⃣ If not admin, check Employee
            EmployeeLogin employee = _repository.GetEmployeeByCredentials(username, password);

            if (employee != null)
            {
                Session["UserId"] = employee.EmployeeId;
                Session["UserName"] = employee.Name;
                Session["UserRole"] = "Employee";
                Session["EmployeeCode"] = employee.EmployeeCode;

                return Json(new
                {
                    success = true,
                    redirectUrl = Url.Action("EmployeeDashboard", "Employee")
                });
            }

            // 3️⃣ Invalid login
            return Json(new
            {
                success = false,
                message = "Invalid username or password"
            });
        }

    }
}