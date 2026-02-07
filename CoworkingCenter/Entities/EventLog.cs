using System;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Domain.Entities
{
    public class EventLog
    {
        public Guid Id { get; set; }
        public EventType EventType { get; set; }
        public string Description { get; set; } = null!;
        public DateTime EventDate { get; set; }
        public Guid? ClientId { get; set; }
        public Client? Client { get; set; }
        public Guid? BookingId { get; set; }
        public Booking? Booking { get; set; }
    }
}