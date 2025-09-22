

using Microsoft.EntityFrameworkCore;
using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.BLL.src.Interface;
using MultiLevelErp.DLL.src.Data;

namespace MultiLevelErp.DLL.src.Repositories
{
    public class BranchRepository : IBranchRepository
    {
        private readonly AppDbContext _context;
        public BranchRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task Add(BranchEntity branch)
        {
          
            _context.Branches.Add(branch);
            await _context.SaveChangesAsync();

        }

        public async Task Update(BranchEntity branch)
        {

            _context.Branches.Update(branch);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(BranchEntity Company)
        {
            _context.Branches.Remove(Company);
            await _context.SaveChangesAsync();
        


        }


        public async Task<BranchEntity> GetBranchById(int id)
        {
            var Branch = await _context.Branches.FindAsync(id);
            return Branch;
        }

    }
}
