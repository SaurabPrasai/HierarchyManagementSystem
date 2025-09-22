using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Role;

namespace MultiLevelErp.BLL.src.Interface
{
    public interface IRoleRepository
    {
        Task Add(RoleEntity roleEntity);
        Task Delete(RoleEntity roleEntity);

        Task Update(RoleEntity roleEntity);

        Task<RoleEntity> GetById(int Id);
    }
}
