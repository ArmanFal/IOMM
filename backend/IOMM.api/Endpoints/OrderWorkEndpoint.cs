using IOMM.api.Data;
using IOMM.api.Models;
using Microsoft.EntityFrameworkCore;

namespace IOMM.api.Endpoints;

public static class OrderWorkEndpoint
{
    public static void MapWorkOrderEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        app.MapPost("/api/workorder/placement",  PlaceWorkOrder);
        app.MapGet("/api/workorder/retrieve", RetrieveWorkOrder);
    }
    private static bool PlaceWorkOrder()
    {
        return true;
    }

    private static async Task<List<WorkOrderDatum>> RetrieveWorkOrder(IommDbContext db)
    {
        return await db.WorkOrderData.ToListAsync();
    }
}