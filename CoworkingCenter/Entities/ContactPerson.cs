using System;

namespace CoworkingCenter.Domain.Entities
{
    public class ContactPerson
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Position { get; set; } = null!;
        public Guid CompanyClientId { get; set; }
        public CompanyClient CompanyClient { get; set; } = null!;
    }
}