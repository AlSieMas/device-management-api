using DeviceManagement.Api.Domain.Enums;

namespace DeviceManagement.Api.Domain.Entities;

public class Device
{
    public const int SerialNumberMaxLength = 100;
    public const int ManeMaxLength = 200;
    public const int LocaationMaxLength = 200;
    public const int FirmwareVersionMaxLength = 50;

    public int Id { get; set; }

    public required string SerialNumber { get; set;}

    public required string Name { get; set; }

    public string? Location { get; set; }

    public DeviceStatus Status { get; set;} = DeviceStatus.Unknown;

    public string? FirmwareVersion { get; set; }

    public DateTimeOffset? LastSeenUtc { get; set; }
}