using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Malith_Test2.DAL.Models.User
{
    public class GetUsersModel
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string StatusName { get; set; }
        public string CreatedAt { get; set; }
    }
}
