using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Malith_Test2.DAL.Models.Employee;
using Malith_Test2.DAL.Connection;

namespace Malith_Test2.DAL.Implementation.Employee
{
    public class EmployeeRepository
    {
        public string GetNextEmployeeCode()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.QueryFirstOrDefault<string>("HR.GetNextEmployeeCodePreview", commandType: CommandType.StoredProcedure);
            }
        }

        public string GetNextEmployeeCodeIncremented()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.QueryFirstOrDefault<string>(
                    "HR.IncrementEmployeeCode",
                    commandType: CommandType.StoredProcedure
                );
            }
        }


        public EmployeeInsertResult InsertEmployee(EmployeeModel employee)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@EmployeeCode", employee.EmployeeCode);
                parameters.Add("@Name", employee.Name);
                parameters.Add("@DesignationId", employee.DesignationId);
                parameters.Add("@DepartmentId", employee.DepartmentId);
                parameters.Add("@Email", employee.Email);
                parameters.Add("@OTRate", employee.OTRate);
                parameters.Add("@StatusId", employee.StatusId);

                return connection.QueryFirstOrDefault<EmployeeInsertResult>(
                    "HR.InsertOrUpdateEmployee",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public EmployeeByIdModel GetEmployeeById(int employeeId)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeId", employeeId);

                return connection.QueryFirstOrDefault<EmployeeByIdModel>(
                    "HR.GetEmployeeById",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public string GetEmployeeCodeById(int employeeId)
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.QueryFirstOrDefault<string>(
                    "[HR].[sp_GetEmployeeCodeById]",
                    new { EmployeeId = employeeId },
                    commandType: CommandType.StoredProcedure
                );
            }
        }


        public EmployeeModel GetEmployeeByCode(string employeeCode)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var employee = connection.QueryFirstOrDefault<EmployeeModel>(
                    "[HR].[GetEmployeeByCode]",
                    new { EmployeeCode = employeeCode },
                    commandType: CommandType.StoredProcedure
                );

                return employee;
            }
        }

        public EmployeePagedResult GetEmployeesPaged(
            string name,
            string email,
            int? designationId,
            int? departmentId,
            int? statusId,
            int page,
            int pageSize)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();

                parameters.Add("@Name", name);
                parameters.Add("@Email", email);
                parameters.Add("@DesignationId", designationId);
                parameters.Add("@DepartmentId", departmentId);
                parameters.Add("@StatusId", statusId);
                parameters.Add("@Page", page);
                parameters.Add("@PageSize", pageSize);

                using (var multi = connection.QueryMultiple(
                    "HR.GetEmployeesPaged",
                    parameters,
                    commandType: CommandType.StoredProcedure))
                {
                    var totalCount = multi.Read<int>().FirstOrDefault();
                    var employees = multi.Read<EmployeeListDto>().ToList();

                    return new EmployeePagedResult
                    {
                        Employees = employees,
                        TotalCount = totalCount
                    };
                }
            }
        }

        public IEnumerable<EmployeeDropdownModel> GetAllEmployees()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.Query<EmployeeDropdownModel>(
                    "HR.GetAllEmployees",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public EmployeeOTDetailsViewModel GetSalaryOTDetails(string employeeCode)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeCode", employeeCode);

                var result = connection.QueryFirstOrDefault<EmployeeOTDetailsViewModel>(
                    "HR.GetSalaryOTDetails",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return result ?? new EmployeeOTDetailsViewModel
                {
                    TotalEarlyOT = 0,
                    TotalNormalOT = 0,
                    TotalOT = 0,
                    TotalOTAmount = 0
                };
            }
        }




    }
}
