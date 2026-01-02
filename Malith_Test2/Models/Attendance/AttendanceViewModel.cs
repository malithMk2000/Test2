using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Malith_Test2.Models.Attendance
{
    public class AttendanceViewModel
    {
        public int AttendanceId { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
    }

}