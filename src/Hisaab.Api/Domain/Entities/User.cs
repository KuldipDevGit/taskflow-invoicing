using Hisaab.Api.Domain.Enums;

namespace Hisaab.Api.Domain.Entities;

// User = a person who logs into Hisaab. Always belongs to exactly one Tenant.
public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; }
    public string Email { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public Role Role { get; set; } = Role.Member;
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public User(Guid tenantId)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("User must belong to a tenant.", nameof(tenantId));
        TenantId = tenantId;
    }

    public void SetPasswordHash(string hash)
    {
        if (string.IsNullOrWhiteSpace(hash))
            throw new ArgumentException("Hash cannot be empty.", nameof(hash));
        PasswordHash = hash;
    }

    public void Deactivate() => IsActive = false;

    public override string ToString() =>
        $"User {{ Id={Id}, Role={Role}, Active={IsActive} }}";

    public string ToDebugString() =>
        $"User {{ {FullName} <{Email}>, Role={Role} }}";
}
