using Microsoft.EntityFrameworkCore;
using SampleSingleAPIForMultipleFunctions.Entities;

namespace SampleSingleAPIForMultipleFunctions.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions options) : base(options)
        {
        }
        public DbSet<Employee> Employees { get; set; }



    }
}
