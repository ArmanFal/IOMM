using IOMM.api.Models;
using Microsoft.EntityFrameworkCore;
using IOMM.api.Models;
using Microsoft.AspNetCore.Mvc;

namespace IOMM.api.Data
{
    public class IommDbContext : DbContext
    {
        public IommDbContext(DbContextOptions<IommDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<EmployeeDatum> EmployeeData { get; set; }

        public virtual DbSet<FacilityDatum> FacilityData { get; set; }

        public virtual DbSet<FacilityEquipmentDatum> FacilityEquipmentData { get; set; }

        public virtual DbSet<WorkOrderDatum> WorkOrderData { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<EmployeeDatum>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("employee_data_pkey");

                entity.ToTable("employee_data");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");
                
                entity.Property(e => e.Role)
                    .HasMaxLength(50)
                    .HasColumnName("role");
                
                entity.Property(e => e.FacilityId).HasColumnName("facility_id");
                
                entity.HasOne(d => d.Facility)
                    .WithMany(p => p.EmployeeData)
                    .HasForeignKey(d => d.FacilityId);
            });

            modelBuilder.Entity<FacilityDatum>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("facility_data_pkey");

                entity.ToTable("facility_data");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<FacilityEquipmentDatum>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("facility_equipment_data_pkey");

                entity.ToTable("facility_equipment_data");

                entity.Property(e => e.Id)
                    .UseIdentityAlwaysColumn()
                    .HasColumnName("id");
                entity.Property(e => e.Name)
                    .HasMaxLength(100)
                    .HasColumnName("name");
            });

            modelBuilder.Entity<WorkOrderDatum>(entity =>
            {
                entity.HasKey(e => e.Id).HasName("work_order_data_pkey");

                entity.ToTable("work_order_data");

                entity.Property(e => e.Id).UseIdentityAlwaysColumn().HasColumnName("id");
                entity.Property(e => e.AssignedById).HasColumnName("assigned_by_id");
                entity.Property(e => e.AssignedToId).HasColumnName("assigned_to_id");
                entity.Property(e => e.Deadline).HasColumnName("deadline");
                entity.Property(e => e.Description).HasMaxLength(2000).HasColumnName("description");
                entity.Property(e => e.FacilityId).HasColumnName("facility_id");

                // Keeping these two Assigned by and to for now
                entity.HasOne(d => d.AssignedBy).WithMany(p => p.WorkOrderDatumAssignedby)
                    .HasForeignKey(d => d.AssignedById)
                    .HasConstraintName("work_order_data_assigned_by_id_fkey");

                entity.HasOne(d => d.AssignedTo).WithMany(p => p.WorkOrderDatumAssignedTo)
                    .HasForeignKey(d => d.AssignedToId)
                    .HasConstraintName("work_order_data_assigned_to_id_fkey");
                
                entity.Property(e => e.Priority).HasColumnName("priority");
                entity.Property(e => e.Status).HasColumnName("status");

                entity.HasOne(d => d.Facility).WithMany(p => p.WorkOrderData)
                    .HasForeignKey(d => d.FacilityId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("work_order_data_facility_id_fkey");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        void OnModelCreatingPartial(ModelBuilder modelBuilder)
        {
        }
    }
}
