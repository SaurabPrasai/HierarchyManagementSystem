using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.User;

namespace MultiLevelErp.BLL.src.Role
{
    public class RoleEntity
    {

        public RoleEntity(string name) {
        Name= name;
        }

        protected RoleEntity() { }

        public int Id { get; set; }

        public string Name { get; set; }

        public List<UserEntity> Users { get; set; } = new List<UserEntity>();


    }
}
