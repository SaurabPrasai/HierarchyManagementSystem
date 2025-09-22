using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Interface;

namespace MultiLevelErp.BLL.src.User
{
    public interface IUserService
    {
        Task AddUser(CreateUserDto user);
        Task UpdateUser(UpdateUserDto user);
        Task DeleteUser(int userId);
    }
    public class UserService:IUserService
    {

        private readonly IUserRepository _userRepository;
         public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task AddUser(CreateUserDto user)
        {
           

            //we do password hashing here

            var Entity =new UserEntity(user.Name, user.Email, user.Password, user.Address, user.RoleId);
            await _userRepository.Add(Entity);  

        }

        public async Task UpdateUser(UpdateUserDto user)
        {

            var ExistingUser = await _userRepository.GetById(user.Id);
            if (ExistingUser == null)
            {
                throw new Exception($"User with {user.Id} does not exist");
            }
            ExistingUser.Name = user.Name;
            ExistingUser.Email = user.Email;
            //password need to be hashed here
            ExistingUser.Address = user.Address;
            ExistingUser.RoleId = user.RoleId;

            await _userRepository.Update(ExistingUser);
        }

        public async Task DeleteUser(int userId)
        {
            var Entity = await _userRepository.GetById(userId);
            if (Entity == null)
            {
                throw new Exception($"Role with ${userId} does not exist");
            }
            await _userRepository.Delete(Entity);
        }



    }
}
