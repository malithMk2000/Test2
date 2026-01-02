using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.Employee
{
    public class EmployeeFilterModel
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public int? DesignationId { get; set; }
        public int? DepartmentId { get; set; }
        public int? StatusId { get; set; }

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
