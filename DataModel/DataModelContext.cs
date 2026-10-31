using System.Reflection;
using DataModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataModel
{
    public class DataModelContext : DbContext
    {
        public DbSet<Tea> Teas { get; set; }

        public DbSet<Brand> Brands { get; set; }

        public DataModelContext(DbContextOptions<DataModelContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}