using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Attendance
{
    public class AttendanceChangeRequestsByIdModel
    {
        public int Id { get; set; }               // RequestId
        public DateTime Date { get; set; }
        public TimeSpan InTime { get; set; }
        public TimeSpan OutTime { get; set; }
        public string Reason { get; set; }
        public string Status { get; set; }
        public string ReasonForReject { get; set; }
    }
}
