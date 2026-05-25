using TaskFlow.ConsoleSketch.Entities;

// Day 1 sketch — wire up the 4 core entities and demonstrate the state machine.

var tenant = new Tenant
{
    Name = "Acme Pvt Ltd",
    Subdomain = "acme",
    Plan = Plan.Pro
};

var owner = new User(tenant.Id)
{
    Email = "kuldip@acme.in",
    FullName = "Kuldip M",
    Role = Role.Owner
};
owner.SetPasswordHash("$2a$11$placeholderbcrypthashvalue");

var client = new Client(tenant.Id)
{
    Name = "Globex Industries",
    Email = "billing@globex.com",
    GSTIN = "27AAAAA0000A1Z5"
};

// Invoice number would come from a per-tenant numbering service (see Hard Problem #1).
var invoice = new Invoice(
    tenantId: tenant.Id,
    clientId: client.Id,
    invoiceNumber: "INV-2026-0001",
    currency: "INR")
{
    SubTotal = 10_000m,
    TaxAmount = 1_800m,        // 18% GST → TotalAmount auto-derives to 11_800
    Notes = "Net-15 terms"
};

Console.WriteLine("=== TaskFlow Day-1 Domain Sketch ===");
Console.WriteLine();
Console.WriteLine("Safe ToString (log-friendly, no PII / no financial data):");
Console.WriteLine($"  {tenant}");
Console.WriteLine($"  {owner}");
Console.WriteLine($"  {client}");
Console.WriteLine($"  {invoice}");

Console.WriteLine();
Console.WriteLine("Debug ToString (explicit opt-in):");
Console.WriteLine($"  {tenant.ToDebugString()}");
Console.WriteLine($"  {owner.ToDebugString()}");
Console.WriteLine($"  {client.ToDebugString()}");
Console.WriteLine($"  {invoice.ToDebugString()}");

Console.WriteLine();
Console.WriteLine("Invoice state machine:");
Console.WriteLine($"  Initial:        {invoice.Status}");
invoice.MarkAsSent();
Console.WriteLine($"  After Send:     {invoice.Status}");
invoice.RecordPayment(invoice.TotalAmount);
Console.WriteLine($"  After Payment:  {invoice.Status}");

Console.WriteLine();
Console.WriteLine("Attempting invalid transition (cancel a paid invoice):");
try
{
    invoice.Cancel();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"  Blocked: {ex.Message}");
}
