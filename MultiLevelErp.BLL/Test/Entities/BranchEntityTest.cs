
using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.BLL.src.Company;
using Xunit;

namespace MultiLevelErp.BLL.Test.Entities
{
    public class BranchEntityTest
    {
        [Fact]
      public  void Constructor_Set_NameLocationAndCompanyId()
        {
            //Arrange
            string Name = "Test Branch", Location = "Test Location";
            int CompanyId = 1;
            //Act
            var Branch = new BranchEntity(Name, Location, CompanyId);
            //Assert
            Assert.Equal(Name, Branch.Name);
            Assert.Equal(Location, Branch.Location);
            Assert.Equal(CompanyId, Branch.CompanyId);
            Assert.True(Branch.IsActive());
            Assert.Equal(BranchEntity.Active, Branch.Status);
        }

        [Fact]
        public void Activate_SetStatus_ToActive()
        {
            //Arrange
            var Branch = new BranchEntity("Test Branch", "Test Location", 1);
            Branch.DeActivate();
            //Act
            Branch.Activate();
            //Assert
            Assert.True(Branch.IsActive());
            Assert.Equal(BranchEntity.Active, Branch.Status);
        }

        [Fact]
        public void Company_Set_Company()
        {
            //Arrange
            var Branch = new BranchEntity("Test Branch", "Test Location", 1);
            var Company = new CompanyEntity("Test Company", "Test Location", 10);


            //Act
            Branch.Company = Company;
            //Assert
            Assert.NotNull(Branch.Company);
            Assert.Equal(Company, Branch.Company);
        }
    }
}
