using System;
using CoworkingCenter.Domain.Enums;

namespace CoworkingCenter.Domain.Entities
{
    public class Payment
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public DateTime PaymentDate { get; set; }
        public PaymentStatus Status { get; set; }
        public Guid BookingId { get; set; }
        public Booking Booking { get; set; } = null!;
    }
}