namespace CoworkingCenter.Domain.Entities
{
    public abstract class Client
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public DateTime RegistrationDate { get; set; }
        public List<Booking> Bookings { get; set; } = new();
        public List<ContactPerson> ContactPersons { get; set; } = new();
    }
}