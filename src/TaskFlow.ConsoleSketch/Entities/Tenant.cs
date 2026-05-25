namespace TaskFlow.ConsoleSketch.Entities;

public enum Plan
{
    Free,
    Pro,
    Enterprise
}

// Tenant = the business/customer using TaskFlow.
// One tenant owns many users, clients, invoices.
public class Tenant
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Subdomain { get; set; } = string.Empty; // e.g. "acme" → acme.taskflow.app
    public Plan Plan { get; set; } = Plan.Free;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Identifier-only — safe for logs. Use ToDebugString for diagnostics.
    public override string ToString() =>
        $"Tenant {{ Id={Id}, Plan={Plan}, Active={IsActive} }}";

    public string ToDebugString() =>
        $"Tenant {{ {Name} ({Subdomain}), Plan={Plan}, Active={IsActive} }}";
}
