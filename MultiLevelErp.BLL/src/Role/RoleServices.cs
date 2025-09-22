using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Interface;

namespace MultiLevelErp.BLL.src.Role
{

    public interface IRoleService {

        Task AddRole(CreateRoleDto Role);
         
        Task UpdateRole(UpdateRoleDto Role);

         Task DeleteRole(int RoleId);

        

    }

    public class RoleServices: IRoleService
    {
        private readonly IRoleRepository _roleRepository;
        public RoleServices(IRoleRepository RoleRepo) {
        _roleRepository = RoleRepo;
        }

        public async Task AddRole(CreateRoleDto Role)
        {
            

            var Entity = new RoleEntity(Role.Name);

            await _roleRepository.Add(Entity);


        }

        public async Task UpdateRole(UpdateRoleDto Role)
        {
            var Entity=await _roleRepository.GetById(Role.Id);
            if (Entity == null)
            {
                throw new Exception($"Role with ${Role.Id} does not exist");
            }
            Entity.Name = Role.Name;
            await _roleRepository.Update(Entity);
           

        }

        public async Task DeleteRole(int RoleId)
        {
            var Entity = await _roleRepository.GetById(RoleId);
            if (Entity == null)
            {
                throw new Exception($"Role with ${RoleId} does not exist");
            }
            await _roleRepository.Delete(Entity);
        }


    }
}
