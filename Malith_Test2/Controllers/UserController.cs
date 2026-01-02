using Malith_Test2.DAL.Implementation.HR;
using Malith_Test2.DAL.Implementation.User;
using Malith_Test2.DAL.Implementation.Employee;
using Malith_Test2.DAL.Models.User;
using Malith_Test2.Models.Users;
using Malith_Test2.Models.Employee;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Malith_Test2.Controllers
{
    public class UserController : Controller
    {
        private readonly SelectOptionRepository _selectRepo = new SelectOptionRepository();
        private readonly UserRepository _userRepository = new UserRepository();
        private readonly EmployeeRepository _employeeRepo = new EmployeeRepository();

        // GET: User
        public ActionResult UserRegistration(int? userId)
        {
            var model = new UserRegistrationViewModel
            {
                Statuses = _selectRepo.GetStatuses()
            };

            // EDIT MODE
            if (userId.HasValue)
            {
                UpdateUserModel user = _userRepository.GetUserById(userId.Value);

                if (user != null)
                {
                    model.UserId = user.UserId;
                    model.EmployeeId= user.EmployeeId;
                    model.Username = user.UserName;
                    model.StatusId = user.StatusId;
                    model.Password = user.Password;
                    model.ConfirmPassword = user.Password;
                }
            }

            return View(model);
        }


        public ActionResult UserList()
        {
            var model = new EmployeeRegistrationViewModel
            {
                Departments = _selectRepo.GetDepartments(),
                Designations = _selectRepo.GetDesignations(),
                Statuses = _selectRepo.GetStatuses()
            };
            return View(model);
        }

        [HttpPost]
        public JsonResult Register(int employeeId, string username, string password)
        {
            try
            {
                // Get selected employee details
                var employee = _employeeRepo.GetEmployeeById(employeeId);
                if (employee == null)
                {
                    return Json(new { success = false, message = "Selected employee not found" });
                }

                var user = new UserModel
                {
                    EmployeeCode = employee.EmployeeCode,
                    UserName = username.Trim(),
                    Password = password.Trim(),
                    StatusId = 1 
                };

                var result = _userRepository.InsertUser(user);

                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                // Log exception if needed
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetUsers(string username, int? statusId, int page = 1, int pageSize = 10)
        {
            try
            {
                var (users, totalCount) = _userRepository.GetUsers(username, statusId, page, pageSize);
                return Json(new { data = users, totalCount = totalCount }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { data = new List<UserModel>(), totalCount = 0, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Update(UserRegistrationViewModel model)
        {
            try
            {
                if (!model.UserId.HasValue || !model.EmployeeId.HasValue)
                {
                    return Json(new { success = false, message = "Invalid user data" });
                }

                string employeeCode = _employeeRepo.GetEmployeeCodeById(model.EmployeeId.Value);

                if (string.IsNullOrEmpty(employeeCode))
                {
                    return Json(new { success = false, message = "Employee not found" });
                }

                var updateModel = new UpdateUserModel
                {
                    UserId = model.UserId.Value,
                    EmployeeCode = employeeCode,
                    UserName = model.Username,
                    StatusId = model.StatusId,
                    Password = string.IsNullOrWhiteSpace(model.Password) ? null : model.Password
                };

                bool result = _userRepository.UpdateUser(updateModel);

                return Json(new
                {
                    success = result,
                    message = result ? "User updated successfully" : "Update failed"
                });
            }
            catch (Exception ex)
            {
                // ✅ LOG THIS DURING DEV
                return Json(new { success = false, message = ex.Message });
            }
        }


    }
}
