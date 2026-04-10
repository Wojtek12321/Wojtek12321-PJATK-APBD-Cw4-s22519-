namespace LegacyRenewalApp;

public interface IInvoiceFactory
{
    RenewalInvoice Create(
        int customerId,
        string normalizedPlanCode,
        string normalizedPaymentMethod,
        Customer customer,
        int seatCount,
        decimal baseAmount,
        decimal discountAmount,
        decimal supportFee,
        decimal paymentFee,
        decimal taxAmount,
        decimal finalAmount,
        string notes);
}

