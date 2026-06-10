namespace Hisaab.Api.Domain.Entities;

// Client = a customer of the tenant. The tenant sends invoices TO clients.
public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? GSTIN { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Client(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Client must belong to a tenant.", nameof(tenantId));
        TenantId = tenantId;
    }

    public override string ToString() =>
        $"Client {{ Id={Id} }}";

    public string ToDebugString() =>
        $"Client {{ {Name} <{Email}> }}";
}
