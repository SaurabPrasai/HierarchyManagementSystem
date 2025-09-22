
using MultiLevelErp.BLL.src.Company;

namespace MultiLevelErp.BLL.src.Interface
{
    public interface ICompanyRepository
    {
        Task Add(CompanyEntity company);
        Task Update(CompanyEntity company);
        Task Delete(CompanyEntity company);

        Task<CompanyEntity> GetCompanyById(int id);
    }
}
