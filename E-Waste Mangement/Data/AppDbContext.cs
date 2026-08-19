//using E_Waste_Management.Data;

using E_Waste_Management.Models;//to connect one folder to another
using Microsoft.EntityFrameworkCore;


namespace E_Waste_Management.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<Permission> Permissions { get; set; }

        public DbSet<PermissionMaster> PermissionMasters { get; set; }
        public DbSet<CreateUser> Users { get; set; }//Table name is Users
        public DbSet<Location> Locations { get; set; }
        public DbSet<SubLocation> SubLocations { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<EmployeeType> EmployeeTypes { get; set; }
        public DbSet<State> States { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<AssetType> AssetTypes { get; set; }
        public DbSet<Asset> Assets { get; set; }

        public DbSet<AssetTransferHistory> AssetTransferHistories { get; set; }
        // for Issue asset
        public DbSet<IssueMaster> IssueMasters { get; set; }

        public DbSet<IssueDetail> IssueDetails { get; set; }

        public DbSet<AssetTypeLocation> AssetTypeLocations { get; set; }

        
    }
}
