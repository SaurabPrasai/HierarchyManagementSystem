using MultiLevelErp.BLL.src.Interface;

namespace MultiLevelErp.BLL.src.CompanyGroup
{

   
    public interface ICompanyGroupService
    {

        Task AddCompanyGroup(CreateCompanyGroupDto CompanyGroup);


        Task UpdateCompanyGroup(UpdateCompanyGroupDto CompanyGroup);

        Task DeleteCompanyGroup(int id);
    }
    public class CompanyGroupService : ICompanyGroupService
    {

        private readonly ICompanyGroupRepository _CompanyGroupRepositoty;

        public CompanyGroupService(ICompanyGroupRepository CompanyGroupRepositoty)
        {
            _CompanyGroupRepositoty = CompanyGroupRepositoty;
        }

           public async Task AddCompanyGroup(CreateCompanyGroupDto CompanyGroup)
        {
            var Entity=new CompanyGroupEntity(CompanyGroup.Name);
            await  _CompanyGroupRepositoty.Add(Entity);
        }


        public async Task UpdateCompanyGroup(UpdateCompanyGroupDto CompanyGroup)
        {
            var ExistingCompanyGroup = await _CompanyGroupRepositoty.GetCompanyGroupById(CompanyGroup.Id);

            if (ExistingCompanyGroup == null)
            {
                throw new Exception($"Company group with {CompanyGroup.Id} does not exist");
            }
            
             ExistingCompanyGroup.Name=CompanyGroup.Name;

            await _CompanyGroupRepositoty.Update(ExistingCompanyGroup);


        }


        public async Task DeleteCompanyGroup(int id)
        {
            var Entity = await _CompanyGroupRepositoty.GetCompanyGroupById(id);

            if (Entity == null)
            {
                throw new Exception($"Company group with {id} does not exist");
            }
            await _CompanyGroupRepositoty.Delete(Entity);

        }
    }
}
