using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Interface;
using MultiLevelErp.BLL.src.User;
using MultiLevelErp.DLL.src.Data;

namespace MultiLevelErp.DLL.src.Repositories
{
    public class UserRepository:IUserRepository
    {


        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(UserEntity user)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync();
        }

        public async Task Update(UserEntity user)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(UserEntity user)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
        }

        public async Task<UserEntity> GetById(int Id)
        {
            return await _context.Users.FindAsync(Id);
        }



    }
}
