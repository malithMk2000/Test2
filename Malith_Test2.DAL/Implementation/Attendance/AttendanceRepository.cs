using Dapper;
using Malith_Test2.DAL.Connection;
using Malith_Test2.DAL.Models.Attendance;
using Malith_Test2.DAL.Models.Attendances;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Implementation.Attendance
{
    public class AttendanceRepository
    {
        public (bool Success, string Message) SaveAttendance(EmployeeAttendanceModel attendance)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@AttendanceId", attendance.AttendanceId); 
                parameters.Add("@EmployeeCode", attendance.EmployeeCode);
                parameters.Add("@EmployeeName", attendance.EmployeeName);
                parameters.Add("@Date", attendance.Date);
                parameters.Add("@InTime", attendance.InTime);
                parameters.Add("@OutTime", attendance.OutTime);

                var result = connection.QueryFirstOrDefault<dynamic>(
                    "[Attendance].[SaveAttendance]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return (result.Success == 1, (string)result.Message);
            }
        }


        public (List<AttendanceViewModel> Data, int TotalCount) GetAttendance(
            string employeeCode,
            DateTime? fromDate,
            DateTime? toDate,
            int page,
            int pageSize)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeCode", employeeCode);
                parameters.Add("@FromDate", fromDate);
                parameters.Add("@ToDate", toDate);
                parameters.Add("@Page", page);
                parameters.Add("@PageSize", pageSize);

                using (var multi = connection.QueryMultiple(
                    "Attendance.GetEmployeeAttendance",
                    parameters,
                    commandType: CommandType.StoredProcedure))
                {
                    var attendanceList = multi.Read<AttendanceViewModel>().ToList();
                    var totalCount = multi.ReadFirst<int>();

                    return (attendanceList, totalCount);
                }
            }
        }

        public (List<EmployeeAttendanceViewModel> Data, int TotalCount, AttendanceOTSummary OTSummary) GetAttendanceByEmployeeCode(
                string employeeCode,
                DateTime? fromDate,
                DateTime? toDate,
                int page,
                int pageSize)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeCode", employeeCode);
                parameters.Add("@FromDate", fromDate);
                parameters.Add("@ToDate", toDate);
                parameters.Add("@Page", page);
                parameters.Add("@PageSize", pageSize);

                using (var multi = connection.QueryMultiple(
                    "Attendance.GetAttendanceByEmployeeCode",
                    parameters,
                    commandType: CommandType.StoredProcedure))
                {
                    var list = multi.Read<EmployeeAttendanceViewModel>().ToList();
                    var totalCount = multi.ReadFirst<int>();
                    var otSummary = multi.ReadFirst<AttendanceOTSummary>();

                    return (list, totalCount, otSummary);
                }
            }
        }

        public (bool Success, string Message) InsertAttendanceChangeRequest(AttendanceChangeRequest request)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeCode", request.EmployeeCode);
                parameters.Add("@AttendanceDate", request.AttendanceDate);
                parameters.Add("@InTime", request.InTime);
                parameters.Add("@OutTime", request.OutTime);
                parameters.Add("@RealInTime", request.RealInTime);
                parameters.Add("@RealOutTime", request.RealOutTime);
                parameters.Add("@Reason", request.Reason);

                // Call stored procedure
                var result = connection.QueryFirstOrDefault<dynamic>(
                    "Attendance.InsertAttendanceChangeRequest",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                // Assuming the SP returns NewRequestId, we can return success based on >0
                int newRequestId = result != null ? Convert.ToInt32(result.NewRequestId) : 0;
                if (newRequestId > 0)
                {
                    return (true, "Attendance change request submitted successfully.");
                }
                else
                {
                    return (false, "Failed to submit attendance change request.");
                }
            }
        }

        public PagedResult<AttendanceChangeRequestModel> GetChangeRequests(
       string employeeId, string status, DateTime? fromDate, DateTime? toDate, int page, int pageSize)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var multi = connection.QueryMultiple(
                    "[Attendance].[GetChangeRequests]",
                    new
                    {
                        EmployeeId = employeeId,
                        Status = status,
                        FromDate = fromDate,
                        ToDate = toDate,
                        Page = page,
                        PageSize = pageSize
                    },
                    commandType: CommandType.StoredProcedure
                );

                // Read the list of requests
                var data = multi.Read<AttendanceChangeRequestModel>().ToList();

                // Read the total count for pagination
                var totalCount = multi.ReadFirst<int>();
                int totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

                return new PagedResult<AttendanceChangeRequestModel>
                {
                    Data = data,
                    TotalPages = totalPages,
                    CurrentPage = page
                };
            }
        }

        public void ApproveChangeRequest(int requestId)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Execute(
                    "[Attendance].[ApproveChangeRequest]",
                    new
                    {
                        RequestId = requestId
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public void RejectChangeRequest(int requestId, string reason)
        {
            using (var connection = DBConnection.GetConnection())
            {
                connection.Execute(
                    "[Attendance].[RejectChangeRequest]",
                    new
                    {
                        RequestId = requestId,
                        Reason = reason
                    },
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public PagedResult<AttendanceChangeRequestsByIdModel> GetChangeRequestsByEmployee(
            string employeeCode,
            string status,
            DateTime? date,
            int page,
            int pageSize)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var multi = connection.QueryMultiple(
                    "[Attendance].[GetMyAttendanceChangeRequests]",
                    new
                    {
                        EmployeeCode = employeeCode,
                        Status = string.IsNullOrWhiteSpace(status) ? null : status,
                        Date = date.HasValue ? date.Value.Date : (DateTime?)null,
                        Page = page,
                        PageSize = pageSize
                    },
                    commandType: CommandType.StoredProcedure
                );

                var data = multi.Read<AttendanceChangeRequestsByIdModel>().ToList();
                int totalCount = multi.ReadFirst<int>();

                return new PagedResult<AttendanceChangeRequestsByIdModel>
                {
                    Data = data,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize),
                    CurrentPage = page
                };
            }
        }

        public bool DeleteAttendance(int attendanceId)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var param = new DynamicParameters();
                param.Add("@AttendanceId", attendanceId);

                int rows = connection.Execute(
                    "[Attendance].[DeleteEmployeeAttendance]",
                    param,
                    commandType: CommandType.StoredProcedure
                );

                return rows > 0;
            }
        }


    }
}
