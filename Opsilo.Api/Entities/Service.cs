namespace Opsilo.Api.Entities
{
    public class Service
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        public decimal? Price { get; set; }
        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
