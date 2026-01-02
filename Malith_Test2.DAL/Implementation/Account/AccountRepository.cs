using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Malith_Test2.DAL.Models;
using Malith_Test2.DAL.Models.Employee;
using Malith_Test2.DAL.Connection;

namespace Malith_Test2.DAL.Implementation.Account
{
    public class AccountRepository
    {
        public Admin GetAdminByCredentials(string username, string password)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserName", username);
                parameters.Add("@Password", password);

                return connection.QueryFirstOrDefault<Admin>(
                    "Admin.ValidateAdminLogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public EmployeeLogin GetEmployeeByCredentials(string username, string password)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@UserName", username);
                parameters.Add("@Password", password);

                return connection.QueryFirstOrDefault<EmployeeLogin>(
                    "HR.ValidateEmployeeLogin",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }
    }
}
