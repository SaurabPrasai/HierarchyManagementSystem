using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.User;

namespace MultiLevelErp.BLL.src.Interface
{
    public interface IUserRepository
    {
        Task Add(UserEntity userEntity);
        Task Delete(UserEntity userEntity);
        Task Update(UserEntity userEntity);
        //Task<UserEntity> GetById(int Id);
        //Task<UserEntity> GetByEmail(string email);
        //Task<List<UserEntity>> GetAll();
        Task<UserEntity> GetById(int roleId);
    }
}
