using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Employee
{
    public class EmployeeOTDetailsViewModel
    {
        public decimal TotalEarlyOT { get; set; }
        public decimal TotalNormalOT { get; set; }
        public decimal TotalOT { get; set; }
        public decimal TotalOTAmount { get; set; }
    }
}
