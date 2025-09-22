using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Interface;

namespace MultiLevelErp.BLL.src.Branch
{
    public interface IBranchService
    {
       Task AddBranch(CreateBranchDto Branch);
        Task UpdateBranch(UpdateBranchDto Branch);
        Task DeleteBranch(int id);
    }
    public class BranchService:IBranchService
    {
        private readonly IBranchRepository _branchRepository;
        public BranchService(IBranchRepository branchRepo)
        {
            _branchRepository = branchRepo;

        }
      public async  Task AddBranch(CreateBranchDto Branch)
        {
            var Entity = new BranchEntity(Branch.Name, Branch.Location, Branch.CompanyId);
            await _branchRepository.Add(Entity);
        }

        public async Task UpdateBranch(UpdateBranchDto Branch)
        {
            var ExistingBranch = await _branchRepository.GetBranchById(Branch.Id);
            if (ExistingBranch == null)
            {
                throw new Exception($"Branch with {Branch.Id} does not exist");
            }
            ExistingBranch.Name = Branch.Name;
            ExistingBranch.Location = Branch.Location;
            ExistingBranch.CompanyId = Branch.CompanyId;
            await _branchRepository.Update(ExistingBranch);
        }

        public async Task DeleteBranch(int id)
        {
            var Entity = await _branchRepository.GetBranchById(id);
            if (Entity == null)
            {
                throw new Exception($"Branch with {id} does not exist");
            }
            await _branchRepository.Delete(Entity);
        }

    }
}
