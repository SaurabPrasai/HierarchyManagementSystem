using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MultiLevelErp.BLL.src.User;

namespace MultiLevelErp.DLL.src.Configuration
{
    public class UserConfiguration:IEntityTypeConfiguration<UserEntity>
    {
        public void  Configure(EntityTypeBuilder<UserEntity> builder) {

            builder.ToTable("users");
            builder.HasKey(u => u.Id);
            builder.Property(u => u.Id).HasColumnName("id");
            builder.Property(u => u.Name).IsRequired().HasMaxLength(50).HasColumnName("name");
            builder.Property(u => u.Email).IsRequired().HasMaxLength(100).HasColumnName("email");
            builder.HasIndex(u => u.Email).IsUnique();
            builder.Property(u => u.Address).IsRequired().HasMaxLength(100).HasColumnName("address");
            builder.Property(u => u.Password).IsRequired().HasMaxLength(100).HasColumnName("password");
            builder.Property(u => u.RoleId).IsRequired().HasColumnName("role_id");
            builder.HasOne(u => u.Role).WithMany(r => r.Users).HasForeignKey(u => u.RoleId).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
