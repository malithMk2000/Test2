using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Malith_Test2.DAL.Models.Attendance
{
    public class EmployeeAttendanceViewModel
    {
        public int AttendanceId { get; set; }
        [JsonConverter(typeof(Newtonsoft.Json.Converters.IsoDateTimeConverter))]
        public DateTime Date { get; set; }
        public string InTime { get; set; }    // changed from TimeSpan
        public string OutTime { get; set; }   // changed from TimeSpan
        public decimal EarlyOT { get; set; }
        public decimal NormalOT { get; set; }
        public decimal TotalOT { get; set; }
    }


}
