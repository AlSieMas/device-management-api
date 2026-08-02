using DeviceManagement.Api.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeviceManagement.Api.Data.Configuration;

public sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    private const int DeviceStatusMaxlength = 32;

    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Devices");

        builder.HasKey(device => device.Id);

        builder.Property(device => device.Id).ValueGeneratedOnAdd();

        builder.Property(device => device.SerialNumber)
            .IsRequired()
            .HasMaxLength(Device.SerialNumberMaxLength);

        builder.HasIndex(device => device.SerialNumber)
            .IsUnique()
            .HasDatabaseName("UX_Devices_Serialnumber");

        builder.Property(device => device.Name)
            .IsRequired()
            .HasMaxLength(Device.NameMaxLength);

        builder.Property(device => device.Location)
            .HasMaxLength(Device.LocationMaxLength)
            .IsRequired(false);

        builder.Property(device => device.Status)
            .HasConversion<string>()
            .HasMaxLength(DeviceStatusMaxlength)
            .IsRequired();

        builder.Property(device => device.FirmwareVersion)
            .HasMaxLength(Device.FirmwareVersionMaxLength)
            .IsRequired(false);

        builder.Property(device => device.LastSeenUtc)
            .IsRequired();
    }
}