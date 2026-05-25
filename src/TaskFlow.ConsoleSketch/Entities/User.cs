namespace TaskFlow.ConsoleSketch.Entities;

public enum Role
{
    Viewer,
    Member,
    Admin,
    Owner
}

// User = a person who logs into TaskFlow. Always belongs to exactly one Tenant.
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; }                          // required, immutable after construction
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;  // only User can mutate
    public Role Role { get; set; } = Role.Member;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("User must belong to a tenant.", nameof(tenantId));
        TenantId = tenantId;
    }

    // Single controlled path for password hash mutation.
    // Real impl would take a plain password + IPasswordHasher; sketch keeps it simple.
    public void SetPasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Hash cannot be empty.", nameof(hash));
        PasswordHash = hash;
    }

    public void Deactivate() => IsActive = false;

    // Identifier-only — no PII in default ToString.
    public override string ToString() =>
        $"User {{ Id={Id}, Role={Role}, Active={IsActive} }}";

    public string ToDebugString() =>
        $"User {{ {FullName} <{Email}>, Role={Role} }}";
}
