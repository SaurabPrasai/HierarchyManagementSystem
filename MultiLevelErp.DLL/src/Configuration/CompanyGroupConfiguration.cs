
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiLevelErp.BLL.src.CompanyGroup;

namespace MultiLevelErp.Configuration
{
    public class CompanyGroupConfiguration:IEntityTypeConfiguration<CompanyGroupEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyGroupEntity> builder)
        {
            builder.ToTable("companygroups");
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).HasColumnName("id");
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100).HasColumnName("company_group_name");
            builder.HasIndex(c => c.Name).IsUnique();
            builder.Property(c => c.Status).IsRequired().HasColumnName("status");
            builder.HasMany(c => c.Companies).WithOne(cg => cg.CompanyGroup);
       
        }
    }
   
}
