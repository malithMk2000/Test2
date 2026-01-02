using System;
using System.Collections.Generic;
using Malith_Test2.DAL.Models.HR;
using System.Linq;
using System.Web;

namespace Malith_Test2.Models.Users
{
    public class UserRegistrationViewModel
    {
        public int? UserId { get; set; }
        public int? EmployeeId { get; set; }
        public string EmployeeCode { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public int StatusId { get; set; }

        public List<StatusDto> Statuses { get; set; }
    }
}