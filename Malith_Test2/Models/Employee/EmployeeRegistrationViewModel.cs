using Malith_Test2.DAL.Models.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Malith_Test2.Models.Employee
{
    public class EmployeeRegistrationViewModel
    {
        // Form fields
        public string EmployeeCode { get; set; }
        public string Name { get; set; }
        public int DesignationId { get; set; }
        public int DepartmentId { get; set; }
        public string Email { get; set; }
        public decimal OTRate { get; set; }
        public int StatusId { get; set; }

        public List<DepartmentDto> Departments { get; set; }
        public List<DesignationDto> Designations { get; set; }
        public List<StatusDto> Statuses { get; set; }
    }
}