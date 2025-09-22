using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.BLL.src.Company;
using MultiLevelErp.BLL.src.CompanyGroup;
using Xunit;

namespace MultiLevelErp.BLL.Test.Entities
{
    public class CompanyEntityTest
    {

        [Fact]
        public  void Constructor_Set_NameLocationAndCompanyGroupId()
        {
            //Arrange
            string Name = "Test Company", Location = "Test Location";
            int CompanyGroupId = 1;
            //Act
            var Company = new CompanyEntity(Name, Location, CompanyGroupId);
            //Assert
            Assert.Equal(Name, Company.Name);
            Assert.Equal(Location, Company.Location);
            Assert.Equal(CompanyGroupId, Company.CompanyGroupId);
            Assert.True(Company.IsActive());
            Assert.Equal(CompanyEntity.Active, Company.Status);

        }

        [Fact]
        public void Activate_SetStatus_ToActive()
        {
            //Arrange
            var Company = new CompanyEntity("Test Company", "Test Location", 1);
            Company.DeActivate();
            //Act
            Company.Activate();
            //Assert
            Assert.True(Company.IsActive());
            Assert.Equal(CompanyEntity.Active, Company.Status);
        }


        [Fact]
        public void BranchList_Initialized_AsEmpty()
        {
            //Arrange and Act
            var Company = new CompanyEntity("Test Company", "Test Location", 1);
            //Assert
            Assert.NotNull(Company.Branches);
            Assert.Empty(Company.Branches);
        }

        [Fact]
        public void BranchList_Set_Branches()
        {
            var Company=new CompanyEntity("Test Company", "Test Location", 1);
            var Branches=new List<BranchEntity>
            {
                new BranchEntity("Branch","Location", 1),
                new BranchEntity("Branch","Location", 1)
            };

            Company.Branches = Branches;

            Assert.NotNull(Company.Branches);
            Assert.Equal(2, Company.Branches.Count);
        }


        [Fact]
        public void CompanyGroup_Set_CompanyGroup()
        {
            //Arrange
            var Company = new CompanyEntity("Test Company", "Test Location", 1);
            var CompanyGroup = new CompanyGroupEntity("Test Company Group");
            //Act
            Company.CompanyGroup = CompanyGroup;
            //Assert
            Assert.NotNull(Company.CompanyGroup);
            Assert.Equal(CompanyGroup, Company.CompanyGroup);
        }

     
    }
}
