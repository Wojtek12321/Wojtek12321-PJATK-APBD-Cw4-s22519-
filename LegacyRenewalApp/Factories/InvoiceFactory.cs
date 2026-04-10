using System;

namespace LegacyRenewalApp
{
    public class InvoiceFactory : IInvoiceFactory
    {
        public RenewalInvoice Create(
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
            string notes)
        {
            return new RenewalInvoice
            {
                InvoiceNumber = GenerateInvoiceNumber(customerId, normalizedPlanCode),
                CustomerName = customer.FullName,
                PlanCode = normalizedPlanCode,
                PaymentMethod = normalizedPaymentMethod,
                SeatCount = seatCount,
                BaseAmount = Math.Round(baseAmount, 2),
                DiscountAmount = Math.Round(discountAmount, 2),
                SupportFee = Math.Round(supportFee, 2),
                PaymentFee = Math.Round(paymentFee, 2),
                TaxAmount = Math.Round(taxAmount, 2),
                FinalAmount = Math.Round(finalAmount, 2),
                Notes = notes.Trim(),
                GeneratedAt = DateTime.UtcNow
            };
        }

        private string GenerateInvoiceNumber(int customerId, string planCode)
        {
            return $"INV-{DateTime.UtcNow:yyyyMMdd}-{customerId}-{planCode}";
        }
    }
}
