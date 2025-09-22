using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiLevelErp.BLL.src.Branch;

namespace MultiLevelErp.Configuration
{
    public class BranchConfiguration:IEntityTypeConfiguration<BranchEntity>
    {
        public void Configure(EntityTypeBuilder<BranchEntity> builder)
        {
            builder.ToTable("branches");
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id).HasColumnName("id");
            builder.Property(b => b.Name).IsRequired().HasMaxLength(100).HasColumnName("branch_name");
            builder.Property(b=>b.Status).IsRequired().HasColumnName("status");
            builder.Property(b => b.CompanyId).IsRequired().HasColumnName("company_id");
            builder.HasOne(c => c.Company).WithMany(b => b.Branches).HasForeignKey(c=>c.CompanyId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
