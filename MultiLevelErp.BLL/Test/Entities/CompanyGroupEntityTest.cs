using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MultiLevelErp.BLL.src.Company;
using MultiLevelErp.BLL.src.CompanyGroup;
using Xunit;

namespace MultiLevelErp.BLL.Test.Entities
{
    public class CompanyGroupEntityTest
    {

        [Fact]
       public void Constructor_Set_NameAndStatus()
        {
            // Arrange
            var name = "Test Company Group";
            // Act
            var CompanyGroup = new CompanyGroupEntity(name);
            // Assert
            Assert.Equal(name, CompanyGroup.Name);
            Assert.True(CompanyGroup.IsActive());
            Assert.Equal(CompanyGroupEntity.Active, CompanyGroup.Status);
        }


        [Fact]
        public void Activate_SetStatus_ToActive()
        {
            var CompanyGroup=new CompanyGroupEntity("Test Company Group");
            CompanyGroup.DeActivate();

            CompanyGroup.Activate();

            Assert.True(CompanyGroup.IsActive());
            Assert.Equal(CompanyGroupEntity.Active, CompanyGroup.Status);

        }

        [Fact]
        public void Deactivate_SetStatusTo_InActive()
        {
            var CompanyGroup = new CompanyGroupEntity("Test Company Group");
            CompanyGroup.DeActivate();

            Assert.False(CompanyGroup.IsActive());
            Assert.Equal(CompanyGroupEntity.InActive, CompanyGroup.Status);

        }


        [Fact]
        public void CompanyList_Initialized_AsEmpty()
        {
            var CompanyGroup = new CompanyGroupEntity("Test Company Group");
            Assert.NotNull(CompanyGroup.Companies);
            Assert.Empty(CompanyGroup.Companies);
        }

        [Fact]
        public void CompanyList_Set_Companies()
        {
            var CompanyGroup = new CompanyGroupEntity("Test Company Group");
            var Companies = new List<CompanyEntity>
            {
                new CompanyEntity("Company 1","Location",12),
                new CompanyEntity("Company 2","Location",12)
            };
           CompanyGroup.Companies = Companies;
           Assert.Equal(2, CompanyGroup.Companies.Count);
       
        }









    }
}
