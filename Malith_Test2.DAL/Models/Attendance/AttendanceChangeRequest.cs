using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Malith_Test2.DAL.Models.Attendances
{
    public class AttendanceChangeRequest
    {
        public int RequestId { get; set; }
        public string EmployeeCode { get; set; }
        public DateTime AttendanceDate { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
        public TimeSpan RealInTime { get; set; }
        public TimeSpan RealOutTime { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string ActionReason { get; set; }
        public DateTime RequestedAt { get; set; }
        public DateTime? ActionedAt { get; set; }
    }
}