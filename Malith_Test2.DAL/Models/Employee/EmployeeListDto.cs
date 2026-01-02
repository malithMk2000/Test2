using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Employee
{
    public class EmployeeListDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public int StatusId { get; set; }
        public string DesignationName { get; set; }
        public string DepartmentName { get; set; }
        public string StatusName { get; set; }
    }

    public class EmployeePagedResult
    {
        public List<EmployeeListDto> Employees { get; set; }
        public int TotalCount { get; set; }
    }


}
