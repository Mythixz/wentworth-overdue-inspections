using InspectNTrack.Api.Models;

namespace InspectNTrack.Api.Services;

public class InspectionService : IInspectionService
{
    private static readonly List<OverdueInspection> _data = new()
    {
        new() { EquipmentId = 1, EquipmentName = "Fire Extinguisher A1", SiteId = 1, DaysSinceLastInspection = 120, DaysOverdue = 30 },
        new() { EquipmentId = 2, EquipmentName = "Emergency Light B2",   SiteId = 1, DaysSinceLastInspection = 200, DaysOverdue = 110 },
        new() { EquipmentId = 3, EquipmentName = "Safety Valve C3",      SiteId = 2, DaysSinceLastInspection = 45,  DaysOverdue = 15 },
        new() { EquipmentId = 4, EquipmentName = "Pressure Gauge D4",    SiteId = 2, DaysSinceLastInspection = null, DaysOverdue = null },
    };

    public IEnumerable<OverdueInspection> GetOverdueInspections(int? siteId, int? minDaysOverdue)
    {
        IEnumerable<OverdueInspection> result = _data;

        if (siteId.HasValue)
            result = result.Where(i => i.SiteId == siteId.Value);

        if (minDaysOverdue.HasValue)
            result = result.Where(i => i.DaysOverdue == null || i.DaysOverdue >= minDaysOverdue.Value);

        return result
            .OrderByDescending(i => i.DaysOverdue == null)
            .ThenByDescending(i => i.DaysOverdue);
    }
}