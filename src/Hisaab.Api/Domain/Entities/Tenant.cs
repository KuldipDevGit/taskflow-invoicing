using Hisaab.Api.Domain.Enums;

namespace Hisaab.Api.Domain.Entities;

// Tenant = the business/customer using Hisaab.
// One tenant owns many users, clients, invoices.
public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty; // e.g. "acme" -> acme.hisaab.app
    public Plan Plan { get; set; } = Plan.Free;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Identifier-only ToString — safe for logs.
    public override string ToString() =>
        $"Tenant {{ Id={Id}, Plan={Plan}, Active={IsActive} }}";

    public string ToDebugString() =>
        $"Tenant {{ {Name} ({Subdomain}), Plan={Plan}, Active={IsActive} }}";
}
