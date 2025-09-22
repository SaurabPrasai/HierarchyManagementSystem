using MultiLevelErp.BLL.src.CompanyGroup;

namespace MultiLevelErp.BLL.src.Interface
{
    public interface ICompanyGroupRepository
    {
        Task Add(CompanyGroupEntity CompanyGroup);
        Task Update(CompanyGroupEntity CompanyGroup);
        Task Delete(CompanyGroupEntity CompanyGroup);

        Task<CompanyGroupEntity> GetCompanyGroupById(int id);
    }
}
