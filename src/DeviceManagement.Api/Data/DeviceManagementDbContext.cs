using DeviceManagement.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DeviceManagement.Api.Data;

public sealed class DeviceManagementDbContext : DbContext
{
    public DeviceManagementDbContext(
        DbContextOptions<DeviceManagementDbContext> options)
        : base(options)
    {
    }

    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(DeviceManagementDbContext).Assembly);
    }
}