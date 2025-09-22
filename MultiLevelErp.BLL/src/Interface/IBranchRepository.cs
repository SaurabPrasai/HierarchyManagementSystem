

using MultiLevelErp.BLL.src.Branch;

namespace MultiLevelErp.BLL.src.Interface
{
    public interface IBranchRepository
    {
        Task Add(BranchEntity company);
        Task Update(BranchEntity company);
        Task Delete(BranchEntity company);

        Task<BranchEntity> GetBranchById(int id);
    }
}
