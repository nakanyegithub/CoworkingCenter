namespace CoworkingCenter.Domain.Entities
{
    public class CompanyClient : Client
    {
        public string CompanyName { get; set; } = null!;
        public string TaxId { get; set; } = null!;
    }
}