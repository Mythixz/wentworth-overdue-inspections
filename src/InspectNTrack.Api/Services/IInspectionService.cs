using InspectNTrack.Api.Models;

namespace InspectNTrack.Api.Services;

public interface IInspectionService
{
    IEnumerable<OverdueInspection> GetOverdueInspections(int? siteId, int? minDaysOverdue);
}