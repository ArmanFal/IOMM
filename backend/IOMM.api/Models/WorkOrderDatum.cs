using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IOMM.api.Models.Enums;

namespace IOMM.api.Models;

public partial class WorkOrderDatum
{
    public int Id { get; set; }

    public int FacilityId { get; set; }

    public int? AssignedById { get; set; }

    public int? AssignedToId { get; set; }

    public DateTime? Deadline { get; set; }

    [MaxLength(2000)]
    public string? Description { get; set; }

    public virtual EmployeeDatum? AssignedBy { get; set; }

    public virtual EmployeeDatum? AssignedTo { get; set; }

    public WorkOrderPriority Priority { get; set; } = WorkOrderPriority.Medium;

    public WorkOrderStatus Status { get; set; } = WorkOrderStatus.Open;

    public virtual FacilityDatum Facility { get; set; } = null!;
}
