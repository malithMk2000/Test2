using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Attendance
{
    public class SubmitAttendanceChangeRequestModel
    {
        public int Id { get; set; }
        public string EmployeeCode { get; set; }
        public string EmployeeName { get; set; }
        public DateTime Date { get; set; }

        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
        public TimeSpan RealInTime { get; set; }     // <-- add
        public TimeSpan RealOutTime { get; set; }    // <-- add

        public string Reason { get; set; }
        public string AdminResponse { get; set; }
        public string Status { get; set; }
    }
}
