namespace IOMM.api.Models.Enums;

using NpgsqlTypes;

public enum WorkOrderStatus
{
    [PgName("Open")] Open,
    [PgName("Assigned")] Assigned,
    [PgName("InProgress")] InProgress,
    [PgName("UnderReview")] UnderReview,
    [PgName("Completed")] Completed
}