using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Role;

namespace MultiLevelErp.BLL.src.User
{
    public class UserEntity
    {

        public UserEntity(string name,string email, string hashedPassword,string address,int roleId)
        {
            Name = name;
            Email = email;
            Password = hashedPassword;
            Address = address;
            RoleId = roleId;
           
        }
        

        protected UserEntity() { }

        public int Id { get; set; }

        public string Name { get; set; }

        public string Email { get; set; }

        public string Address { get; set; }

        public string Password { get; set; }

        public int RoleId { get; set; }

        public RoleEntity Role { get; set; }

    }
}
