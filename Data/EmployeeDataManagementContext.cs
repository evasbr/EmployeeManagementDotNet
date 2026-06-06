using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EmployeeDataManagement.Models;

namespace EmployeeDataManagement.Data
{
    public class EmployeeDataManagementContext : DbContext
    {
        public EmployeeDataManagementContext(DbContextOptions<EmployeeDataManagementContext> options)
            : base(options)
        {
        }

        public DbSet<EmployeeDataManagement.Models.Employee> Employee { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>()
                .HasIndex(u => u.HashedNIK)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .HasQueryFilter(e => e.DeletedAt == null);
        }
    }
}
