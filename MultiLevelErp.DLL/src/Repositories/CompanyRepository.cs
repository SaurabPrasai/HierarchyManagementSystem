

using MultiLevelErp.BLL.src.Company;
using MultiLevelErp.BLL.src.Interface;
using MultiLevelErp.DLL.src.Data;

namespace MultiLevelErp.DLL.src.Repositories
{
    public class CompanyRepository:ICompanyRepository
    {
        private readonly AppDbContext _context;
       public CompanyRepository(AppDbContext context) {
        _context = context;
        }

       public async Task Add(CompanyEntity company)
        {
             _context.Companies.Add(company);
            await _context.SaveChangesAsync();
        }

        public async Task Update(CompanyEntity company)
        {

             _context.Companies.Update(company);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(CompanyEntity Company)
        {
             _context.Companies.Remove(Company);
              await _context.SaveChangesAsync();
            

        }


        public async Task<CompanyEntity> GetCompanyById(int id)
        {
            var Company = await _context.Companies.FindAsync(id);
            return Company;
        }

    }
}
