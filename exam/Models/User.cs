using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static exam.Models.User;

namespace exam.Models
{
    public class User
    {
        public User(Guid id, string userName, string password, RoleType role)
        {
            Id = id;
            UserName = userName;
            Password = password;
            Role = role;
        }

        public User(string userName, string password, RoleType role)
        {
            Id = Guid.NewGuid();
            UserName = userName;
            Password = password;
            Role = role;
        }

        public Guid Id { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public enum RoleType
        {
            user,
            manager,
            admin
        }
        public RoleType Role { get; set; }
    }
}
