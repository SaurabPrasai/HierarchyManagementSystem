using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Moq;
using MultiLevelErp.BLL.src.Company;
using MultiLevelErp.BLL.src.Interface;
using Xunit;

namespace MultiLevelErp.BLL.Test.Services
{
    public class CompanyServiceTest
    {
        private readonly Mock<ICompanyRepository> MockRepo = new Mock<ICompanyRepository>();

        [Fact]
        public async Task AddCompany_ValidName_AddCompanySuccessfully()
        {
            var CompanyService = new CompanyService(MockRepo.Object);
            var Company = new CreateCompanyDto
            {
                Name = "Test Company",
                Location= "Test Location",
                CompanyGroupId = 1

            };

            await CompanyService.AddCompany(Company);

            MockRepo.Verify(x => x.Add(It.Is<CompanyEntity>(C => C.Name == Company.Name && C.Location == Company.Location && C.CompanyGroupId == Company.CompanyGroupId)), Times.Once);
        }

        [Fact]
        public async Task UpdateCompany_IsInvalidId_ThrowException()
        {
            var CompanyService = new CompanyService(MockRepo.Object);




            var Company = new UpdateCompanyDto
            {
                Id = 1
            };

            var Exception = await Assert.ThrowsAsync<Exception>(async () => await CompanyService.UpdateCompany(Company));
            Assert.Equal($"Company with {Company.Id} does not exist", Exception.Message);


        }

        [Fact]
        public async Task UpdateCompany_IsValidId_UpdateCompanySuccessfully()
        {
            var CompanyService = new CompanyService(MockRepo.Object);
            var Company = new UpdateCompanyDto
            {
                Id = 1,
                Name = "new name",
                Location = "new location",
                CompanyGroupId = 20
            };

            var FakeEntity = new CompanyEntity("old name", "location", 20);

            typeof(CompanyEntity).GetProperty("Id")!
                .SetValue(FakeEntity, Company.Id);

            MockRepo.Setup(x => x.GetCompanyById(Company.Id)).ReturnsAsync(FakeEntity);

            await CompanyService.UpdateCompany(Company);

            MockRepo.Verify(x => x.GetCompanyById(Company.Id), Times.Once);
            MockRepo.Verify(x => x.Update(It.Is<CompanyEntity>(G => G.Id == Company.Id && G.Name == Company.Name && G.Location == Company.Location && G.CompanyGroupId == Company.CompanyGroupId)), Times.Once);


        }

        [Fact]
        public async Task DeleteCompany_IsInvalidId_ThrowException()
        {
            var CompanyService = new CompanyService(MockRepo.Object);
            var Company = new UpdateCompanyDto
            {
                Id = 1
            };
            var Exception = await Assert.ThrowsAsync<Exception>(async () => await CompanyService.DeleteCompany(Company.Id));
            Assert.Equal($"Company with {Company.Id} does not exist", Exception.Message);
        }

        [Fact]
        public async Task DeleteCompany_IsValidId_DeleteCompanySuccessfully()
        {
            var CompanyService = new CompanyService(MockRepo.Object);
            int Id = 1;
            var FakeEntity = new CompanyEntity("old name", "location", 20);
            typeof(CompanyEntity).GetProperty("Id")!
                .SetValue(FakeEntity, Id);
            MockRepo.Setup(x => x.GetCompanyById(Id)).ReturnsAsync(FakeEntity);
            await CompanyService.DeleteCompany(Id);
            MockRepo.Verify(x => x.GetCompanyById(Id), Times.Once);
            MockRepo.Verify(x => x.Delete(It.Is<CompanyEntity>(G => G.Id == Id)), Times.Once);
        }
    }
}
