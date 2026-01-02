using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Malith_Test2.Models.Attendance
{
    public class AttendanceChangeRequestViewModel
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
        public string Reason { get; set; }
        public TimeSpan RealInTime { get; set; }
        public TimeSpan RealOutTime { get; set; }
        public string Status { get; set; }
    }

}