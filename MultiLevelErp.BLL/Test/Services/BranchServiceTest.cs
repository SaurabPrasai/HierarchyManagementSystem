using Moq;
using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.BLL.src.Interface;
using Xunit;

namespace MultiLevelErp.BLL.Test.Services
{
    public class BranchServiceTest
    {
        private Mock<IBranchRepository> MockRepo = new Mock<IBranchRepository>();

        [Fact]
        public async Task AddBranch_ValidValue_AddBranchSuccessfully()
        {
            var BranchService=new BranchService(MockRepo.Object);
            var Branch = new CreateBranchDto
            {
                Name = "Test Branch",
                Location= "Test Location",
                CompanyId = 1
            };
            await BranchService.AddBranch(Branch);
            MockRepo.Verify(x => x.Add(It.Is<BranchEntity>(B=>B.Name==Branch.Name && B.Location==Branch.Location && B.CompanyId==Branch.CompanyId )), Times.Once);
        }



        [Fact]
        public async Task UpdateBranch_IsInValidId_ThrowException()
        {
            var BranchService = new BranchService(MockRepo.Object);
            var Branch = new UpdateBranchDto
            {
                Id = 1
            };
            var Exception = await Assert.ThrowsAsync<Exception>(async () => await BranchService.UpdateBranch(Branch));

            Assert.Equal($"Branch with {Branch.Id} does not exist", Exception.Message);

        }

        [Fact]
        public async Task UpdateBranch_IsValidId_UpdateBranchSuccessfully()
        {
            var BranchService=new BranchService(MockRepo.Object);
            var Branch = new UpdateBranchDto
            {
                Id = 1,
                Name = "new name",
                Location = "new location",
                CompanyId = 10
            };
            var FakeEntity = new BranchEntity("old name", "old location", 10);
            typeof(BranchEntity).GetProperty("Id").SetValue(FakeEntity, Branch.Id);
            MockRepo.Setup(x => x.GetBranchById(Branch.Id)).ReturnsAsync(FakeEntity);

            await BranchService.UpdateBranch(Branch);

            MockRepo.Verify(x=>x.GetBranchById(Branch.Id),Times.Once);
            MockRepo.Verify(x=>x.Update(It.Is<BranchEntity>(B=>B.Id == Branch.Id && B.Name==Branch.Name && B.Location==Branch.Location && B.CompanyId==Branch.CompanyId)),Times.Once);

        }


        [Fact]
        public async Task DeleteBranch_IsInvaldId_ThrowException()
        {
            var BranchService = new BranchService(MockRepo.Object);
            int Id = 1;
            var Exception = await Assert.ThrowsAsync<Exception>(async () => await BranchService.DeleteBranch(Id));

            Assert.Equal($"Branch with {Id} does not exist", Exception.Message);

        }


        [Fact]
        public async Task DeleteBranch_IsValdId_ThrowException()
        {
            var BranchService = new BranchService(MockRepo.Object);

            int Id = 1;

            var FakeEntity = new BranchEntity("name", "location", 10);
            typeof(BranchEntity).GetProperty("Id").SetValue(FakeEntity, Id);
            MockRepo.Setup(x => x.GetBranchById(Id)).ReturnsAsync(FakeEntity);

            await BranchService.DeleteBranch(Id);

            MockRepo.Verify(x => x.Delete(It.Is<BranchEntity>(B => B.Id == Id)), Times.Once);

        }

    }
}
