using IOMM.api.Data;
using Microsoft.EntityFrameworkCore;

namespace IOMM.api.Endpoints;

public static class EmployeeEndpoint
{
    public static void MapEmployeeEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        
        app.MapGet("/api/employees", async (IommDbContext db) =>
        {
            return await db.EmployeeData.ToListAsync();
        });
        
        app.MapGet("/test/employees/names", async (IommDbContext db) =>
        {
            return await db.EmployeeData.Select(employee => employee.Name).ToListAsync();
        });
    }
}