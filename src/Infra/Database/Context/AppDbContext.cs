using Zyn.Infra.Database.Configurations;

using Microsoft.EntityFrameworkCore;

namespace Zyn.Infra.Database.Context;

public class DBContext : DbContext
{
    public DBContext(DbContextOptions<DBContext> options) : base(options)
    {
    }
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(DeviceConfiguration).Assembly
        );
    }
}