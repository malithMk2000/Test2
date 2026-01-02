using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Holiday
{
    public class HolidayDisplayModel
    {
        public int HolidayId { get; set; }
        public DateTime HolidayDate { get; set; }
        public string HolidayName { get; set; }
        public string HolidayType { get; set; }
        public string DayType { get; set; }
        public string Description { get; set; }
        public string ColorCode { get; set; } // New Property for Color
    }
}
