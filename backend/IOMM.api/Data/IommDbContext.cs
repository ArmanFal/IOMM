using Microsoft.EntityFrameworkCore;
using IOMM.API.Models;

namespace IOMM.Api.Data
{
    public class IommDbContext : DbContext
    {
        public IommDbContext(DbContextOptions<IommDbContext> options) : base(options)
        {
            
        }
        
        // public DbSet<Facility> Facilities { get; set; }
        //
        // protected override void OnModelCreating(ModelBuilder modelBuilder)
        // {
        //     
        // }
    }
}
