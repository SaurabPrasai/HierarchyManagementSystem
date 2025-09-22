
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiLevelErp.BLL.src.Company;

namespace MultiLevelErp.Configuration
{
    public class CompanyConfiguration:IEntityTypeConfiguration<CompanyEntity>
    {
        public void Configure(EntityTypeBuilder<CompanyEntity> builder)
        {
            builder.ToTable("companies");
            builder.HasKey(c => c.Id);
            builder.Property(c=>c.Id).HasColumnName("id");
            builder.Property(c => c.Name).IsRequired().HasMaxLength(100).HasColumnName("company_name");
            builder.Property(c => c.CompanyGroupId).IsRequired().HasColumnName("company_group_id");
            builder.Property(c => c.Status).IsRequired().HasColumnName("status");
            builder.Property(c => c.Location).IsRequired().HasMaxLength(100).HasColumnName("location");
            builder.HasOne(cg => cg.CompanyGroup).WithMany(c => c.Companies).HasForeignKey(c=>c.CompanyGroupId).OnDelete(DeleteBehavior.Cascade);
        }
    }
   
}
