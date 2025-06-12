namespace AttendanceEngine.Entities.Dtos.Response.Device;

public class DeviceRegisterResponse
{
    public required string Message { get; set; }
    public required Guid Marker { get; set; }
    public required DateTime ValidUntil { get; set; }
}