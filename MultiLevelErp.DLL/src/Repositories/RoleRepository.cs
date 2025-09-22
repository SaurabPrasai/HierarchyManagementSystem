using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Interface;
using MultiLevelErp.BLL.src.Role;
using MultiLevelErp.DLL.src.Data;

namespace MultiLevelErp.DLL.src.Repositories
{
    public class RoleRepository:IRoleRepository
    {
        private readonly AppDbContext _context;
        public RoleRepository(AppDbContext roleDbContext)
        {
            _context = roleDbContext;
        }

        public async Task Add(RoleEntity role)
        {
            _context.Roles.Add(role);
            await _context.SaveChangesAsync();

        }

        public async Task Update(RoleEntity role)
        {
             _context.Roles.Update(role);
            await _context.SaveChangesAsync();

        }

        public async Task Delete(RoleEntity role)
        {
            _context.Roles.Remove(role);
            await _context.SaveChangesAsync();

        }

       public async Task<RoleEntity> GetById(int Id)
        {
            return await _context.Roles.FindAsync(Id);
        }


    }
}
