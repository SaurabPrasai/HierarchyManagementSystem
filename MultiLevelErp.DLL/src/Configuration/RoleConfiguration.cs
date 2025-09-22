
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using MultiLevelErp.BLL.src.Role;


namespace MultiLevelErp.DLL.src.Configuration
{
    public class RoleConfiguration:IEntityTypeConfiguration<RoleEntity>
    {
        public void Configure(EntityTypeBuilder<RoleEntity> builder) {

            builder.ToTable("roles");
            builder.HasKey(r=>r.Id);
            builder.Property(r=>r.Id).HasColumnName("id");
            builder.Property(r=>r.Name).HasMaxLength(50).HasColumnName("name");
            builder.HasIndex(r=>r.Name).IsUnique();
        
        }
    }
}
