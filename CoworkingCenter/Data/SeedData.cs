using CoworkingCenter.Domain.Entities;
using CoworkingCenter.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CoworkingCenter.Infrastructure.Data
{
    public static class SeedData
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Workspaces.Any())
            {
                return;
            }

           
            var equipment = new Equipment[]
            {
                new Equipment { Id = Guid.NewGuid(), Type = EquipmentType.Projector, Name = "Проектор Epson" },
                new Equipment { Id = Guid.NewGuid(), Type = EquipmentType.Whiteboard, Name = "Маркерная доска" },
                new Equipment { Id = Guid.NewGuid(), Type = EquipmentType.CoffeeMachine, Name = "Кофемашина Philips" },
                new Equipment { Id = Guid.NewGuid(), Type = EquipmentType.Monitor, Name = "Монитор 27\"" },
                new Equipment { Id = Guid.NewGuid(), Type = EquipmentType.Printer, Name = "Принтер HP" },
                new Equipment { Id = Guid.NewGuid(), Type = EquipmentType.Phone, Name = "IP-телефон" }
            };

            context.Equipment.AddRange(equipment);

           
            var workspaces = new Workspace[]
            {
                new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Open Space 1",
                    Type = WorkspaceType.OpenSpace,
                    Capacity = 20,
                    HourlyRate = 500,
                    Status = WorkspaceStatus.Active
                },
                new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Переговорная A",
                    Type = WorkspaceType.MeetingRoom,
                    Capacity = 8,
                    HourlyRate = 1200,
                    Status = WorkspaceStatus.Active
                },
                new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Приватный офис 101",
                    Type = WorkspaceType.PrivateOffice,
                    Capacity = 4,
                    HourlyRate = 2500,
                    Status = WorkspaceStatus.Active
                },
                new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Open Space 2",
                    Type = WorkspaceType.OpenSpace,
                    Capacity = 15,
                    HourlyRate = 400,
                    Status = WorkspaceStatus.Active
                },
                new Workspace
                {
                    Id = Guid.NewGuid(),
                    Name = "Переговорная B",
                    Type = WorkspaceType.MeetingRoom,
                    Capacity = 6,
                    HourlyRate = 1000,
                    Status = WorkspaceStatus.Active
                }
            };

            context.Workspaces.AddRange(workspaces);
            context.SaveChanges();

            
            var workspaceEquipments = new List<WorkspaceEquipment>();

           
            workspaceEquipments.Add(new WorkspaceEquipment
            {
                WorkspaceId = workspaces[1].Id,
                EquipmentId = equipment[0].Id,
                Quantity = 1
            });
            workspaceEquipments.Add(new WorkspaceEquipment
            {
                WorkspaceId = workspaces[1].Id,
                EquipmentId = equipment[1].Id,
                Quantity = 1
            });

            
            workspaceEquipments.Add(new WorkspaceEquipment
            {
                WorkspaceId = workspaces[2].Id,
                EquipmentId = equipment[3].Id,
                Quantity = 2
            });
            workspaceEquipments.Add(new WorkspaceEquipment
            {
                WorkspaceId = workspaces[2].Id,
                EquipmentId = equipment[5].Id,
                Quantity = 1
            });

            context.WorkspaceEquipments.AddRange(workspaceEquipments);
            context.SaveChanges();
        }
    }
}