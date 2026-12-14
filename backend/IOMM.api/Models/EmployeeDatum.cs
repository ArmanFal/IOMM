using System;
using System.Collections.Generic;

namespace IOMM.api.Models;

public partial class EmployeeDatum
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string Role { get; set; } = null!;
    
    public int FacilityId { get; set; }
    
    public virtual FacilityDatum Facility { get; set; } = null!;

    // Supposedly EF generated this during scaffolding, keeping them for now might remove later
    public virtual ICollection<WorkOrderDatum> WorkOrderDatumAssignedby { get; set; } = new List<WorkOrderDatum>();
    public virtual ICollection<WorkOrderDatum> WorkOrderDatumAssignedTo { get; set; } = new List<WorkOrderDatum>();
}
