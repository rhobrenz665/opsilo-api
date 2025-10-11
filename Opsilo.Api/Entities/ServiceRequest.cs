using Opsilo.Api.Entities;

namespace Opsilo.Entities
{
    public class ServiceRequest
    {
        public Guid Id { get; set; }
        public Guid ServiceId { get; set; }
        public Service? Service { get; set; }

        public Guid CustomerId { get; set; }
        public Person? Customer { get; set; }

        public Guid? TechnicianId { get; set; }
        public Person? Technician { get; set; }

        public string? Notes { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
        public DateTime? CompletedAt { get; set; }

        public Guid TenantId { get; set; }
        public Tenant? Tenant { get; set; }
    }
}
