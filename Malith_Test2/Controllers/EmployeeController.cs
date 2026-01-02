using Dapper;
using Malith_Test2.DAL.Implementation.Employee;
using Malith_Test2.DAL.Implementation.HR;
using Malith_Test2.DAL.Models.Employee;
using Malith_Test2.Models.Employee;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace Malith_Test2.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeRepository _repository = new EmployeeRepository();
        private readonly SelectOptionRepository _selectRepo = new SelectOptionRepository();
        // GET: EmployeeRegistration
        public ActionResult EmployeeRegistration(string employeeCode = null)
        {
            var model = new EmployeeRegistrationViewModel
            {
                Departments = _selectRepo.GetDepartments(),
                Designations = _selectRepo.GetDesignations(),
                Statuses = _selectRepo.GetStatuses()
            };

            // ✅ EDIT MODE
            if (!string.IsNullOrWhiteSpace(employeeCode))
            {
                var emp = _repository.GetEmployeeByCode(employeeCode);

                if (emp != null)
                {
                    model.EmployeeCode = emp.EmployeeCode;
                    model.Name = emp.Name;
                    model.DepartmentId = emp.DepartmentId;
                    model.DesignationId = emp.DesignationId;
                    model.Email = emp.Email;
                    model.OTRate = emp.OTRate;
                    model.StatusId = emp.StatusId;

                    ViewBag.IsEdit = true;
                }
            }

            return View(model);
        }


        public ActionResult EmployeeList()
        {
            var model = new EmployeeRegistrationViewModel
            {
                Departments = _selectRepo.GetDepartments(),
                Designations = _selectRepo.GetDesignations(),
                Statuses = _selectRepo.GetStatuses()
            };
            return View(model);
        }

        [HttpGet]
        public JsonResult GetEmployees(EmployeeFilterModel model)
        {
            try
            {
                var result = _repository.GetEmployeesPaged(
                    model.Name,
                    model.Email,
                    model.DesignationId,
                    model.DepartmentId,
                    model.StatusId,
                    model.Page,
                    model.PageSize
                );

                return Json(new
                {
                    data = result.Employees,
                    totalCount = result.TotalCount
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    data = new List<object>(),
                    totalCount = 0,
                    message = ex.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }


        public JsonResult GetAllEmployees()
        {
            var employees = _repository.GetAllEmployees()
                .Select(e => new { e.EmployeeId, e.EmployeeCode, e.Name })
                .ToList();
            return Json(employees, JsonRequestBehavior.AllowGet);
        }


        public ActionResult EmployeeDashboard()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetNextEmployeeCode()
        {
            try
            {
                var code = _repository.GetNextEmployeeCode();
                return Json(new { success = true, code = code }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult Register(EmployeeRegisterModel model)
        {
            if (string.IsNullOrEmpty(model.EmployeeCode) || string.IsNullOrEmpty(model.Name))
            {
                return Json(new
                {
                    success = false,
                    message = "Required fields are missing."
                });
            }

            var employee = new EmployeeModel
            {
                EmployeeCode = model.EmployeeCode,
                Name = model.Name,
                DesignationId = model.DesignationId,
                DepartmentId = model.DepartmentId,
                Email = model.Email,
                OTRate = model.OTRate,
                StatusId = model.StatusId
            };

            var result = _repository.InsertEmployee(employee);

            if (result.Success == 1)
            {
                return Json(new
                {
                    success = true,
                    message = result.Message,
                    employeeId = result.EmployeeId
                });
            }

            return Json(new
            {
                success = false,
                message = result.Message
            });
        }

        public ActionResult GetSalaryOTDetails()
        {
            try
            {
                var employeeCode = Session["EmployeeCode"]?.ToString();

                if (string.IsNullOrEmpty(employeeCode))
                {
                    return Json(new { error = "Employee code not found in session" }, JsonRequestBehavior.AllowGet);
                }

                var result = _repository.GetSalaryOTDetails(employeeCode);

                return Json(new
                {
                    totalEarlyOT = result.TotalEarlyOT,
                    totalNormalOT = result.TotalNormalOT,
                    totalOT = result.TotalOT,
                    totalOTAmount = result.TotalOTAmount
                }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Log the error here if you have logging
                return Json(new { error = "An error occurred while fetching OT details" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}