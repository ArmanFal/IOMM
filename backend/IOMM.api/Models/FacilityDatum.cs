using System;
using System.Collections.Generic;

namespace IOMM.api.Models;

public partial class FacilityDatum
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<WorkOrderDatum> WorkOrderData { get; set; } = new List<WorkOrderDatum>();
    
    public virtual ICollection<EmployeeDatum> EmployeeData { get; set; } = new List<EmployeeDatum>();
}
