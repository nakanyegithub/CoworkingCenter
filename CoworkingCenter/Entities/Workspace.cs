using System;
using System.Collections.Generic;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Domain.Entities
{
    public class Workspace
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public WorkspaceType Type { get; set; }
        public int Capacity { get; set; }
        public decimal HourlyRate { get; set; }
        public WorkspaceStatus Status { get; set; }
        public List<WorkspaceEquipment> WorkspaceEquipments { get; set; } = new();
        public List<Booking> Bookings { get; set; } = new();
    }
}