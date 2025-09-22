

using Moq;
using MultiLevelErp.BLL.src.CompanyGroup;
using MultiLevelErp.BLL.src.Interface;

using Xunit;

namespace MultiLevelErp.BLL.Test.Services
{
   
    public class CompanyGroupServiceTest
    {
        private readonly Mock<ICompanyGroupRepository> MockRepo = new Mock<ICompanyGroupRepository>();


             [Fact]
             public async Task AddCompanyGroup_ValidName_AddCompanyGroupSuccessfully()
        {
            //Arrange
            var CompanyGroupService=new CompanyGroupService(MockRepo.Object);
            var CompanyGroup = new CreateCompanyGroupDto
            {
                Name = "Test Company Group"
            };
            //Act
              await CompanyGroupService.AddCompanyGroup(CompanyGroup);

            //Assert
            MockRepo.Verify(x => x.Add(It.IsAny<CompanyGroupEntity>()), Times.Once);

        }


          [Fact]
        public async Task UpdateCompanyGroup_IsInValidId_ThrowsExpection()
        {
            var CompanyGroupService = new CompanyGroupService(MockRepo.Object);
            var CompanyGroup = new UpdateCompanyGroupDto
            {
                Id = 1
            };
        
            var Exception=await Assert.ThrowsAsync<Exception>(()=> CompanyGroupService.UpdateCompanyGroup(CompanyGroup));
            Assert.Equal($"Company group with {CompanyGroup.Id} does not exist", Exception.Message);


        }

          [Fact]
        public async Task UpdateCompanyGroup_IsValidId_UpdateCompanyGroupSuccessfully()
        {
            //Arrange
            var CompanyGroupService =new CompanyGroupService(MockRepo.Object);

            //assume
            var GroupId=2;

            //user patako dara
            var CompanyGroup = new UpdateCompanyGroupDto
            {
                Id = GroupId,
                Name = "Test Company Group"
            };

            var FakeEntity = new CompanyGroupEntity("Old Name");



            typeof(CompanyGroupEntity)
             .GetProperty("Id")!
             .SetValue(FakeEntity, GroupId);

            MockRepo.Setup(x => x.GetCompanyGroupById(GroupId)).ReturnsAsync(FakeEntity);
            
            //Act
            await CompanyGroupService.UpdateCompanyGroup(CompanyGroup);

            //Assert
            MockRepo.Verify(x => x.GetCompanyGroupById(GroupId), Times.Once);
            MockRepo.Verify(x=>x.Update(It.Is<CompanyGroupEntity>(G=>G.Id==CompanyGroup.Id&&G.Name==CompanyGroup.Name)), Times.Once);
        }


        [Fact]
        public async Task DeleteCompanyGroup_IsInvalidId_ThrowException()
        {
            var CompanyGroupService = new CompanyGroupService(MockRepo.Object);
            int Id = 1;
            var Exception = await Assert.ThrowsAsync<Exception>(() => CompanyGroupService.DeleteCompanyGroup(Id));
            Assert.Equal($"Company group with {Id} does not exist", Exception.Message);
        }

        [Fact]
        public async Task DeleteCompanyGroup_IsValidId_DeleteCompanyGroupSuccessfully()
        {
            //Arrange
            var CompanyGroupService = new CompanyGroupService(MockRepo.Object);
            int Id = 1;
            var FakeEntity = new CompanyGroupEntity("Test Name");

               typeof(CompanyGroupEntity)
             .GetProperty("Id")!
             .SetValue(FakeEntity, Id);

            MockRepo.Setup(x => x.GetCompanyGroupById(Id)).ReturnsAsync(FakeEntity);

            //Act
            await CompanyGroupService.DeleteCompanyGroup(Id);

            //Assert
            MockRepo.Verify(x=>x.Delete(It.Is<CompanyGroupEntity>(G=>G.Id==Id)), Times.Once);
        }
    }
}
