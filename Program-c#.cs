public enum InvoiceStatus
{
    Draft,
    Finalized,
    Paid,
}

public enum BillingType
{
    FlatRate,
    UsageBased,
    Tiered
}

public class Tenant
{
    public string Name { get; set; }
    public BillingType Billing { get; set; }
    public Subscription Subscription { get; set; }
    public List<Invoice> Invoices { get; set; } = new List<Invoice>();
}

public class Invoice
{
    public string Id { get; set; }
    public decimal Amount { get; set; }
    public InvoiceStatus Status { get; set; }
    public DateTime DueDate { get; set; }
}

public class BillingSystem
{
    private List<Tenant> tenants = new List<Tenant>();
    public void AddTenant(Tenant tenant)
    {
        tenants.Add(tenant);
    }
    public void GenerateInvoice(Tenant tenant, decimal amount)
    {
        var invoice = new Invoice
        {
            Id = Guid.NewGuid().ToString(),
            Amount = amount,
            Status = InvoiceStatus.Draft,
            DueDate = DateTime.Now.AddDays(30)
        };
        tenant.Invoices.Add(invoice);
    }
    public void FinalizeInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Finalized;
    }
    public void PayInvoice(Invoice invoice)
    {
        invoice.Status = InvoiceStatus.Paid;
    }
}