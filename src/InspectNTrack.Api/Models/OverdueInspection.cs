namespace InspectNTrack.Api.Models;

public class OverdueInspection
{
    public int EquipmentId { get; set; }
    public string EquipmentName { get; set; } = string.Empty;
    public int SiteId { get; set; }
    public int? DaysSinceLastInspection { get; set; }
    public int? DaysOverdue { get; set; }
}