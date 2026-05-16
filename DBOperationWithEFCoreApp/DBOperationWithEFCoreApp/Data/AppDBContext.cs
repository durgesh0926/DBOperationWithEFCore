using Microsoft.EntityFrameworkCore;

namespace DBOperationWithEFCoreApp.Data
{
    public class AppDBContext : DbContext
    {
        public  AppDBContext(DbContextOptions<AppDBContext> options) :base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Designation>()
                .HasData( new Designation() { DesignationId=1,DesignationName="Manager" },
				new Designation() { DesignationId = 2, DesignationName = "Assosiate Manager" },
				new Designation() { DesignationId = 3, DesignationName = "Senior" },
				new Designation() { DesignationId = 4, DesignationName = "Junior" },
				new Designation() { DesignationId = 5, DesignationName = "Assosiate" },
				new Designation() { DesignationId = 6, DesignationName = "Trainee" }
                );
		}
		public DbSet<Employee> Employees { get; set; }
		public DbSet<Designation> Designations { get; set; }
		public DbSet<SalaryDetail> SalaryDetails { get; set; }

	}
}
