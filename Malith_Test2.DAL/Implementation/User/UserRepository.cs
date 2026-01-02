using Dapper;
using Malith_Test2.DAL.Connection;
using Malith_Test2.DAL.Models.User;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Implementation.User
{
    public class UserRepository
    {
        public (bool Success, string Message) InsertUser(UserModel user)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@EmployeeCode", user.EmployeeCode);
                parameters.Add("@UserName", user.UserName);
                parameters.Add("@Password", user.Password); 
                parameters.Add("@StatusId", user.StatusId);
                parameters.Add("@CreatedAt", DateTime.Now);

                var result = connection.QueryFirstOrDefault<dynamic>(
                    "HR.InsertUser",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                bool success = result.Success == 1;
                string message = result.Message;

                return (success, message);
            }
        }

        public (List<GetUsersModel> Users, int TotalCount) GetUsers(string username, int? statusId, int page, int pageSize)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@Username", username);
                parameters.Add("@StatusId", statusId);
                parameters.Add("@Page", page);
                parameters.Add("@PageSize", pageSize);

                using (var multi = connection.QueryMultiple("HR.GetUsers", parameters, commandType: CommandType.StoredProcedure))
                {
                    var users = multi.Read<GetUsersModel>().ToList();
                    var totalCount = multi.ReadFirst<int>();
                    return (users, totalCount);
                }
            }
        }

        public UpdateUserModel GetUserById(int userId)
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.QueryFirstOrDefault<UpdateUserModel>(
                    "[HR].[sp_GetUserById]",
                    new { UserId = userId },
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public bool UpdateUser(UpdateUserModel model)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new
                {
                    UserId = model.UserId,
                    EmployeeCode = model.EmployeeCode,
                    UserName = model.UserName,
                    Password = model.Password,
                    StatusId = model.StatusId
                };

                int rows = connection.Execute(
                    "[HR].[sp_UpdateUser]",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );

                return true;
            }
        }

    }
}
