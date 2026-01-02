using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.HR
{
    public class DepartmentDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    }

    public class DesignationDto
    {
        public int DesignationId { get; set; }
        public string DesignationName { get; set; }
    }

    public class StatusDto
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
    }

}
