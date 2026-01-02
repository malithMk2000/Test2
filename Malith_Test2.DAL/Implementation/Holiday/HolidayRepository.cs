using Dapper;
using Malith_Test2.DAL.Connection;
using Malith_Test2.DAL.Models.Holiday;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Implementation.Holiday
{
    public class HolidayRepository
    {
        public async Task<int> AddHolidayTypeAsync(int id, string typeName, string colorCode)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@HolidayTypeId", id); // Pass ID (0 for new, >0 for edit)
                parameters.Add("@TypeName", typeName);
                parameters.Add("@ColorCode", colorCode);

                return await connection.ExecuteScalarAsync<int>("HR.usp_AddHolidayType", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        public async Task<IEnumerable<HolidayTypeModel>> GetAllHolidayTypesAsync()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return await connection.QueryAsync<HolidayTypeModel>(
                    "HR.usp_GetHolidayTypes",
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public async Task<int> DeleteHolidayTypeAsync(int id)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@HolidayTypeId", id);
                return await connection.ExecuteScalarAsync<int>("HR.usp_DeleteHolidayType", parameters, commandType: CommandType.StoredProcedure);
            }
        }

        // Change parameter type to HolidayDataModel
        public async Task<int> SaveHolidayAsync(HolidayDataModel holiday)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@HolidayId", holiday.HolidayId);
                parameters.Add("@HolidayDate", holiday.HolidayDate);
                parameters.Add("@HolidayName", holiday.HolidayName);
                parameters.Add("@HolidayType", holiday.HolidayType);
                parameters.Add("@DayType", holiday.DayType);
                parameters.Add("@Description", holiday.Description);

                return await connection.ExecuteScalarAsync<int>(
                    "HR.usp_SaveHoliday",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public async Task<IEnumerable<HolidayDisplayModel>> GetAllHolidaysAsync()
        {
            using (var connection = DBConnection.GetConnection())
            {
                return await connection.QueryAsync<HolidayDisplayModel>(
                    "HR.usp_GetHolidays",
                    commandType: CommandType.StoredProcedure
                );
            }
        }

        public async Task<int> DeleteHolidayAsync(int id)
        {
            using (var connection = DBConnection.GetConnection())
            {
                var parameters = new DynamicParameters();
                parameters.Add("@HolidayId", id);

                // Execute the soft delete stored procedure
                return await connection.ExecuteScalarAsync<int>(
                    "HR.usp_DeleteHoliday",
                    parameters,
                    commandType: CommandType.StoredProcedure
                );
            }
        }
    }
}
