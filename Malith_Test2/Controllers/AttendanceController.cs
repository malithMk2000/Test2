using Malith_Test2.DAL.Implementation.Attendance;
using Malith_Test2.DAL.Implementation.Employee;
using Malith_Test2.DAL.Models.Attendance;
using Malith_Test2.DAL.Models.Attendances;
using Malith_Test2.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Malith_Test2.Controllers
{
    public class AttendanceController : Controller
    {

        private readonly AttendanceRepository _attendanceRepo = new AttendanceRepository();
        private readonly EmployeeRepository _employeeRepo = new EmployeeRepository();

        public ActionResult Index()
        {
            if (Session["AdminId"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
        // GET: Attendance
        public ActionResult AttendanceManagement()
        {
            return View();
        }

        public ActionResult EmployeeAttendance()
        {
            return View();
        }

        public ActionResult AttendanceChangeRequest(int? id, DateTime? date, TimeSpan? inTime, TimeSpan? outTime)
        {
            // Initialize model
            var model = new AttendanceChangeRequestViewModel
            {
                Id = id ?? 0,
                Date = date ?? DateTime.Today,
                InTime = inTime ?? TimeSpan.Zero,
                OutTime = outTime ?? TimeSpan.Zero,
                RealInTime = TimeSpan.Zero,
                RealOutTime = TimeSpan.Zero,
                Reason = string.Empty
            };

            return View(model);
        }



        public ActionResult ViewAttendanceChangeRequests()
        {
            return View();
        }

        public ActionResult OTRates()
        {
            return View();
        }

        [HttpPost]
        public JsonResult SaveAttendance(EmployeeAttendanceModel model)
        {
            try
            {
                if (model == null)
                    return Json(new { success = false, message = "Invalid data." });

                var employee = _employeeRepo.GetEmployeeById(model.EmployeeId);
                if (employee == null)
                    return Json(new { success = false, message = "Employee not found." });

                model.EmployeeCode = employee.EmployeeCode;
                model.EmployeeName = employee.Name;

                var result = _attendanceRepo.SaveAttendance(model);

                return Json(new { success = result.Success, message = result.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "An error occurred: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult GetAllAttendance(
    int page = 1,
    int pageSize = 10,
    string employeeId = null,
    DateTime? fromDate = null,
    DateTime? toDate = null)
        {
            if (string.IsNullOrWhiteSpace(employeeId))
                employeeId = null;

            var result = _attendanceRepo.GetAttendance(employeeId, fromDate, toDate, page, pageSize);

            // Map EmployeeId using EmployeeCode
            foreach (var attendance in result.Data)
            {
                var employee = _employeeRepo.GetEmployeeByCode(attendance.EmployeeCode);
                attendance.EmployeeId = employee?.EmployeeId ?? 0; 
            }

            int totalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);

            return Json(new
            {
                data = result.Data,
                totalPages = totalPages,
                currentPage = page
            }, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult GetMyAttendance(
    DateTime? fromDate,
    DateTime? toDate,
    int page = 1,
    int pageSize = 10)
        {
            if (Session["EmployeeCode"] == null)
            {
                return Json(new
                {
                    data = new List<object>(),
                    totalPages = 0,
                    otSummary = new
                    {
                        totalEarlyOT = 0,
                        totalNormalOT = 0,
                        totalOT = 0
                    }
                }, JsonRequestBehavior.AllowGet);
            }

            string employeeCode = Session["EmployeeCode"].ToString();

            var result = _attendanceRepo.GetAttendanceByEmployeeCode(
                employeeCode,
                fromDate,
                toDate,
                page,
                pageSize
            );

            int totalPages = (int)Math.Ceiling((double)result.TotalCount / pageSize);

          
            var formattedData = result.Data.Select(a => new
            {
                a.AttendanceId,
                Date = a.Date.ToString("yyyy-MM-dd"),      
                InTime = string.IsNullOrEmpty(a.InTime)
                            ? ""
                            : a.InTime.Substring(0, 5),    
                OutTime = string.IsNullOrEmpty(a.OutTime)
                            ? ""
                            : a.OutTime.Substring(0, 5),   
                a.EarlyOT,
                a.NormalOT,
                a.TotalOT
            }).ToList();

            return Json(new
            {
                data = formattedData,
                totalPages = totalPages,
                otSummary = new
                {
                    totalEarlyOT = result.OTSummary.TotalEarlyOT,
                    totalNormalOT = result.OTSummary.TotalNormalOT,
                    totalOT = result.OTSummary.TotalOT
                }
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SubmitChangeRequest(SubmitAttendanceChangeRequestModel model)
        {
            if (Session["EmployeeCode"] == null)
                return Json(new { success = false, message = "User session expired." });

            try
            {
                var request = new AttendanceChangeRequest
                {
                    EmployeeCode = Session["EmployeeCode"].ToString(),
                    AttendanceDate = model.Date,
                    InTime = model.InTime,
                    OutTime = model.OutTime,
                    RealInTime = model.RealInTime,
                    RealOutTime = model.RealOutTime,
                    Reason = model.Reason
                };

                _attendanceRepo.InsertAttendanceChangeRequest(request);

                return Json(new { success = true, message = "Attendance change request submitted successfully!"});
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpGet]
        public ActionResult GetChangeRequests(
            string employeeId,
            string status,
            DateTime? fromDate,
            DateTime? toDate,
            int page = 1,
            int pageSize = 10)
        {
            employeeId = string.IsNullOrWhiteSpace(employeeId) ? null : employeeId;
            status = string.IsNullOrWhiteSpace(status) ? null : status;

            var result = _attendanceRepo.GetChangeRequests(
                employeeId, status, fromDate, toDate, page, pageSize
            );

            var data = result.Data.Select(r => new
            {
                Id = r.Id,
                EmployeeName = r.EmployeeName,
                Date = r.Date.ToString("yyyy-MM-dd"),
                InTime = r.InTime.ToString(@"hh\:mm"),
                OutTime = r.OutTime.ToString(@"hh\:mm"),
                Reason = r.Reason,
                AdminResponse = r.AdminResponse, // ❗ FIXED
                Status = r.Status
            });

            return Json(new { data, totalPages = result.TotalPages }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult ApproveRequest(int id)
        {

            _attendanceRepo.ApproveChangeRequest(id);

            return Json(new { success = true });
        }

        [HttpPost]
        public ActionResult RejectRequest(int id, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
            {
                return Json(new { success = false, message = "Rejection reason is required" });
            }

            _attendanceRepo.RejectChangeRequest(id, reason);

            return Json(new { success = true });
        }

        [HttpGet]
        public JsonResult GetMyChangeRequests(
    int page = 1,
    int pageSize = 10,
    string status = null,
    DateTime? date = null)
        {
            // 🔒 Ensure employee is logged in
            if (Session["EmployeeCode"] == null)
            {
                return Json(new { success = false }, JsonRequestBehavior.AllowGet);
            }

            string employeeCode = Session["EmployeeCode"].ToString();

            // ✅ Normalize filters (SAME STYLE as other method)
            status = string.IsNullOrWhiteSpace(status) ? null : status;
            date = date.HasValue ? date.Value.Date : (DateTime?)null;

            var result = _attendanceRepo.GetChangeRequestsByEmployee(
                employeeCode,
                status,
                date,
                page,
                pageSize
            );

            // ✅ Format response data (important for JS)
            var data = result.Data.Select(r => new
            {
                Id = r.Id,
                Date = r.Date.ToString("yyyy-MM-dd"),
                InTime = r.InTime.ToString(@"hh\:mm"),
                OutTime = r.OutTime.ToString(@"hh\:mm"),
                Reason = r.Reason,
                Status = r.Status,
                ReasonForReject = r.ReasonForReject ?? ""
            });

            return Json(new
            {
                data,
                totalPages = result.TotalPages,
                currentPage = result.CurrentPage
            }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAttendance(int attendanceId)
        {
            try
            {
                bool result = _attendanceRepo.DeleteAttendance(attendanceId);

                if (result)
                {
                    return Json(new { success = true, message = "Attendance deleted successfully" });
                }
                else
                {
                    return Json(new { success = false, message = "Attendance not found" });
                }
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    message = "Error while deleting attendance"
                });
            }
        }

    }



}