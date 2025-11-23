using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignmentSession_03_EFCORE.AirlineDBcontext
{
    internal class AirDbcontext :DbContext

    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=.;Database=AIR_ASSIGNMENTSESSION03_BY_MH;Trusted_Connection=true;TrustServerCertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
            base.OnModelCreating(modelBuilder);
           
            
        }
        public DbSet<Aircraft> Aircrafts { get; set; }
        public DbSet<Aircraft_Routes> Aircraft_Routes { get; set; }
        public DbSet<AirLine_Phone> AirLine_Phones { get; set; }
        public DbSet<AirLine> AirLines { get; set; }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Emp_Qualification> Emp_Qualifications { get; set; }
        public DbSet<Route> Route { get; set; }
        public DbSet<Transaction> Transactions { get; set; }


    }
}
