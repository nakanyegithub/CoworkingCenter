using System;
using System.Collections.Generic;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Domain.Entities
{
    public class Booking
    {
        public Guid Id { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
        public Guid ClientId { get; set; }
        public Client Client { get; set; } = null!;
        public Guid WorkspaceId { get; set; }
        public Workspace Workspace { get; set; } = null!;
        public List<Payment> Payments { get; set; } = new();
    }
}