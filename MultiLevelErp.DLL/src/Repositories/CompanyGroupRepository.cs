using MultiLevelErp.BLL.src.CompanyGroup;
using MultiLevelErp.BLL.src.Interface;
using MultiLevelErp.DLL.src.Data;


namespace MultiLevelErp.DLL.src.Repositories
{
    public class CompanyGroupRepository:ICompanyGroupRepository
    {
        private readonly AppDbContext  _Context;
        public CompanyGroupRepository(AppDbContext db)
        {
            _Context = db;
        }
        public async Task  Add(CompanyGroupEntity companyGroup)
        {
            _Context.CompanyGroups.Add(companyGroup);
            await _Context.SaveChangesAsync();
        }
        public async Task Update(CompanyGroupEntity companyGroup)
        {
             _Context.CompanyGroups.Update(companyGroup);
            await _Context.SaveChangesAsync();
        }

        public async Task Delete(CompanyGroupEntity CompanyGroup)
        {
         
                _Context.CompanyGroups.Remove(CompanyGroup);
                await _Context.SaveChangesAsync();
            
        }


     public async Task<CompanyGroupEntity> GetCompanyGroupById(int id)
        {
            var CompanyGroup= await _Context.CompanyGroups.FindAsync(id);
            return CompanyGroup;
        }
    }
}
