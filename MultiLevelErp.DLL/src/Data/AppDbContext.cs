using MultiLevelErp.Configuration;
using Microsoft.EntityFrameworkCore;
using MultiLevelErp.DLL.src.Configuration;
using MultiLevelErp.BLL.src.CompanyGroup;
using MultiLevelErp.BLL.src.Company;
using MultiLevelErp.BLL.src.Branch;
using MultiLevelErp.BLL.src.Role;
using MultiLevelErp.BLL.src.User;

namespace MultiLevelErp.DLL.src.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

     //public DbSet<UserModel> Users { get; set; }

        
      public DbSet<CompanyGroupEntity> CompanyGroups { get; set; }
       public DbSet<CompanyEntity> Companies { get; set; }

       public DbSet<BranchEntity> Branches { get; set; }

        public DbSet<RoleEntity> Roles { get; set; }

        public DbSet<UserEntity> Users { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new CompanyGroupConfiguration());
            modelBuilder.ApplyConfiguration(new CompanyConfiguration());
            modelBuilder.ApplyConfiguration(new BranchConfiguration());
            modelBuilder.ApplyConfiguration(new RoleConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());
        }
    }
}
