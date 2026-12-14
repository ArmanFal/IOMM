namespace IOMM.api.Models.Enums;
using NpgsqlTypes;

public enum WorkOrderPriority
{
    [PgName("Low")] Low, 
    [PgName("Medium")] Medium,
    [PgName("High")] High,
    [PgName("Critical")] Critical
}