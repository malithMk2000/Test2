using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Attendance
{
    public class EmployeeAttendanceModel
    {
        public int EmployeeId { get; set; }
        public int AttendanceId { get; set; }

        public string EmployeeCode { get; set; } = string.Empty;

        public string EmployeeName { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public TimeSpan InTime { get; set; }

        public TimeSpan OutTime { get; set; }

    }
}
