using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Employee
{
    public class EmployeeModel
    {
        public int? EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public string Email { get; set; }
        public decimal OTRate { get; set; }
        public int StatusId { get; set; }
    }
}
