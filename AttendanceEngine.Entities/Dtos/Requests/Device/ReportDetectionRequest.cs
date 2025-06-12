

namespace AttendanceEngine.Entities.Dtos.Requests.Device;

public class ReportDetectionRequest
{
    public required string Key { get; set; }
    public required Guid ScannerMarker { get; set; }
    public required Guid[] FoundMarkers { get; set; }
}