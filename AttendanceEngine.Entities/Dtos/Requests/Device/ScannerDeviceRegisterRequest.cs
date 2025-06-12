
namespace AttendanceEngine.Entities.Dtos.Requests.Device;

public class ScannerDeviceRegisterRequest
{
    public required Guid ClassroomId { get; set; }
    public required Guid Marker { get; set; }
}