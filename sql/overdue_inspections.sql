DECLARE @Today DATE = CAST(GETDATE() AS DATE);

SELECT
    e.EquipmentId,
    e.Name AS EquipmentName,
    e.SiteId,
    DATEDIFF(DAY, s.LastInspectedDate, @Today) AS DaysSinceLastInspection,
    DATEDIFF(DAY, DATEADD(DAY, s.FrequencyDays, s.LastInspectedDate), @Today) AS DaysOverdue
FROM Equipment e
INNER JOIN InspectionSchedule s ON e.EquipmentId = s.EquipmentId
WHERE e.IsActive = 1
    AND s.IsActive = 1
    AND (
        s.LastInspectedDate IS NULL
        OR @Today > DATEADD(DAY, s.FrequencyDays, s.LastInspectedDate)
    )
ORDER BY
    CASE WHEN s.LastInspectedDate IS NULL THEN 1 ELSE 0 END DESC,
    DaysOverdue DESC;