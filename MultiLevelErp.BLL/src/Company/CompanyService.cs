
using MultiLevelErp.BLL.src.Interface;


namespace MultiLevelErp.BLL.src.Company
{
    
        public interface ICompanyService
    {
        Task AddCompany(CreateCompanyDto Company);

        Task UpdateCompany(UpdateCompanyDto Company);

        Task DeleteCompany(int id);


    }
    public class CompanyService : ICompanyService
    {

        private readonly ICompanyRepository _companyRepository;

        public CompanyService(ICompanyRepository companyRepository)
        {
            _companyRepository = companyRepository;
        }



        public async Task AddCompany(CreateCompanyDto company)
        {
            var Entity = new CompanyEntity(company.Name,company.Location,company.CompanyGroupId);
            await _companyRepository.Add(Entity);

        }

        public async Task UpdateCompany(UpdateCompanyDto company)
        {

            var ExistingCompany = await _companyRepository.GetCompanyById(company.Id);
            if (ExistingCompany == null)
            {
                throw new Exception($"Company with {company.Id} does not exist");
            }
            ExistingCompany.Name = company.Name;
            ExistingCompany.Location = company.Location;
            ExistingCompany.CompanyGroupId = company.CompanyGroupId;
          

            await _companyRepository.Update(ExistingCompany);

        }


        public async Task DeleteCompany(int id)
        {
            var Entity = await _companyRepository.GetCompanyById(id);
            if (Entity == null)
            {
                throw new Exception($"Company with {id} does not exist");
            }
            await _companyRepository.Delete(Entity);
        }




    }
}

