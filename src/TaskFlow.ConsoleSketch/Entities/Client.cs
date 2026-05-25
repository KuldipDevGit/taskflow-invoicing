namespace TaskFlow.ConsoleSketch.Entities;

// Client = a customer of the tenant. The tenant sends invoices TO clients.
public class Client
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; }                          // required, immutable
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? GSTIN { get; set; } // optional Indian tax ID
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Client(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Client must belong to a tenant.", nameof(tenantId));
        TenantId = tenantId;
    }

    // Identifier-only — Name and Email are PII.
    public override string ToString() =>
        $"Client {{ Id={Id} }}";

    public string ToDebugString() =>
        $"Client {{ {Name} <{Email}> }}";
}
