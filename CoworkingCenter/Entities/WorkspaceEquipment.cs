using System;

namespace CoworkingCenter.Domain.Entities
{
    public class WorkspaceEquipment
    {
        public Guid WorkspaceId { get; set; }
        public Workspace Workspace { get; set; } = null!;
        public Guid EquipmentId { get; set; }
        public Equipment Equipment { get; set; } = null!;
        public int Quantity { get; set; }
    }
}