using Hisaab.Api.Domain.Enums;

namespace Hisaab.Api.Domain.Entities;

// Invoice = a bill the tenant sends to a client.
public class Invoice
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid TenantId { get; }
    public string InvoiceNumber { get; }
    public Guid ClientId { get; }
    public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public InvoiceStatus Status { get; private set; } = InvoiceStatus.Draft;
    public decimal SubTotal { get; set; }
    public decimal TaxAmount { get; set; }

    // Derived — never stored independently.
    public decimal TotalAmount => SubTotal + TaxAmount;

    public string Currency { get; }
    public string? Notes { get; set; }

    public Invoice(Guid tenantId, Guid clientId, string invoiceNumber, string currency)
    {
        if (tenantId == Guid.Empty)
            throw new ArgumentException("Invoice must belong to a tenant.", nameof(tenantId));
        if (clientId == Guid.Empty)
            throw new ArgumentException("Invoice must reference a client.", nameof(clientId));
        if (string.IsNullOrWhiteSpace(invoiceNumber))
            throw new ArgumentException("InvoiceNumber is required.", nameof(invoiceNumber));
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required.", nameof(currency));

        TenantId = tenantId;
        ClientId = clientId;
        InvoiceNumber = invoiceNumber;
        Currency = currency;
        DueDate = IssueDate.AddDays(15);
    }

    // ── State machine ──────────────────────────────────────────────
    // Draft   -> Sent | Cancelled
    // Sent    -> Paid | Overdue | Cancelled
    // Overdue -> Paid | Cancelled
    // Paid    -> (terminal)
    // Cancelled -> (terminal)

    public void MarkAsSent()
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException($"Cannot send invoice in {Status} status.");
        Status = InvoiceStatus.Sent;
    }

    public void RecordPayment(decimal amount)
    {
        if (Status != InvoiceStatus.Sent && Status != InvoiceStatus.Overdue)
            throw new InvalidOperationException($"Cannot record payment on invoice in {Status} status.");
        if (amount < TotalAmount)
            throw new ArgumentException("Partial payments are not supported in the Day-1 scaffold.");
        Status = InvoiceStatus.Paid;
    }

    public void MarkAsOverdue()
    {
        if (Status != InvoiceStatus.Sent)
            throw new InvalidOperationException($"Only Sent invoices can become Overdue (was {Status}).");
        Status = InvoiceStatus.Overdue;
    }

    public void Cancel()
    {
        if (Status == InvoiceStatus.Paid)
            throw new InvalidOperationException("Cannot cancel a paid invoice. Issue a refund instead.");
        Status = InvoiceStatus.Cancelled;
    }

    public override string ToString() =>
        $"Invoice {{ Id={Id}, Number={InvoiceNumber}, Status={Status} }}";

    public string ToDebugString() =>
        $"Invoice {{ {InvoiceNumber}, {Status}, {Currency} {TotalAmount} }}";
}
