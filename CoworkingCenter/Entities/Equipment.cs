using System;
using System.Collections.Generic;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Domain.Entities
{
    public class Equipment
    {
        public Guid Id { get; set; }
        public EquipmentType Type { get; set; }
        public string Name { get; set; } = null!;
        public List<WorkspaceEquipment> WorkspaceEquipments { get; set; } = new();
    }
}