using IOMM.api.Data;
using Microsoft.EntityFrameworkCore;

namespace IOMM.api.Endpoints;

public record DashboardItem(
    string Name, 
    string Icon, 
    string Route, 
    string Permission
);

public static class EmployeeEndpoint
{
    public static void MapEmployeeEndpoints(this WebApplication app)
    {
        ArgumentNullException.ThrowIfNull(app);
        string pattern = "/api/employee";
        app.MapGet(pattern + "/GetAll", async (IommDbContext db) =>
        {
            return await db.EmployeeData.ToListAsync();
        });
        
        app.MapGet(pattern + "/GetAllNames", async (IommDbContext db) =>
        {
            return await db.EmployeeData.Select(employee => employee.Name).ToListAsync();
        });

        app.MapGet(pattern + "/dashboard/tools", () =>
        {
            return new List<DashboardItem>
            {
                new("Overview", "home", "/dashboard", "view_dashboard"),
                new("Work Orders", "assignment", "/workorders", "view_workorders"),
                new("Employees", "people", "/employees", "manage_employees"),
                new("Inventory", "inventory", "/inventory", "view_inventory"),
                new("Equipment", "build", "/equipment", "view_equipment"),
                new("Settings", "settings", "/settings", "manage_settings")
            };
        });
    }
}