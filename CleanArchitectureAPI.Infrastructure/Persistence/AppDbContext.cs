using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace CleanArchitectureAPI.Infrastructure.Persistence
{

    // TODO:
    // Create a IApplicationDbContext within Application/Interfaces, register it Infrastructure/DependencyInjection.cs. 
    // With this we get rid of the unneccessary IRepository<T> abstraction and use EF Core directly
    // within the Service layer.

    // When ready to use EF Core, inherit DbContext and register via DI:
    // services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));
    public class AppDbContext
    {
        //public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        //{ }

        // Add DbSet<T> properties for your aggregates/entities, e.g.:
        // public DbSet<TodoItem> TodoItems { get; set; } = null!;

        // Override OnModelCreating if you need custom mapping
        //protected override void OnModelCreating(ModelBuilder modelBuilder)
        //{
            //base.OnModelCreating(modelBuilder);

            // Configure entity mappings here:
            // modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        //}
    }
}
