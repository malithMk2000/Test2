using Malith_Test2.DAL.Models.HR;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Malith_Test2.DAL.Connection;
using Dapper;

namespace Malith_Test2.DAL.Implementation.HR
{
    public class SelectOptionRepository
    {
        public List<DepartmentDto> GetDepartments()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.Query<DepartmentDto>(
                    "HR.GetAllDepartments",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<DesignationDto> GetDesignations()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.Query<DesignationDto>(
                    "HR.GetAllDesignations",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }

        public List<StatusDto> GetStatuses()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return connection.Query<StatusDto>(
                    "HR.GetAllStatuses",
                    commandType: CommandType.StoredProcedure
                ).ToList();
            }
        }
    }
}
