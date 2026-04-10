using System;

namespace LegacyRenewalApp
{
    public class SubscriptionRenewalService
    {
        private readonly ICustomerRepository customerRepository;
        private readonly ISubscriptionPlanRepository planRepository;
        private readonly IBillingGateway billingGateway;
        private readonly IDiscountService discountService;
        private readonly MinimumSubtotalRule minimumSubtotalRule;
        private readonly AdditionalFeesService additionalFeesService;
        private  readonly ITaxService taxService;
        private readonly IInvoiceFactory invoiceFactory;


        
        public SubscriptionRenewalService()
        {
            customerRepository = new CustomerRepository();
            planRepository = new SubscriptionPlanRepository();
            billingGateway = new LegacyBillingGatewayAdapter();
            taxService = new TaxService(new TaxCalculator());
            minimumSubtotalRule = new MinimumSubtotalRule();
            invoiceFactory = new InvoiceFactory();
            discountService = new DiscountService(new SeatDiscountFactory(), new SegmentDiscountCalculator(), new LoyaltyDiscountCalculator(), new LoyaltyPointsCalculator());
            additionalFeesService = new AdditionalFeesService(new SupportFeeCalculator(), new PaymentFeeFactory());
        }

        public RenewalInvoice CreateRenewalInvoice(int customerId, string planCode, int seatCount, string paymentMethod, bool includePremiumSupport, bool useLoyaltyPoints)
        {
            var validator = new RenewalInvoiceValidator();
            var customer = customerRepository.GetById(customerId);
            
            validator.Validate(customerId, planCode, seatCount, paymentMethod);

            string normalizedPlanCode = planCode.Trim().ToUpperInvariant();
            string normalizedPaymentMethod = paymentMethod.Trim().ToUpperInvariant();
            
            var plan = planRepository.GetByCode(normalizedPlanCode);

            if (!customer.IsActive)
                throw new InvalidOperationException("Inactive customers cannot renew subscriptions");

            decimal baseAmount = (plan.MonthlyPricePerSeat * seatCount * 12m) + plan.SetupFee;

            var discount = discountService.CalculateDiscount(customer, plan, seatCount, baseAmount, useLoyaltyPoints);

            decimal discountAmount = discount.Amount;
            string notes = discount.Notes;
            decimal subtotalAfterDiscount = baseAmount - discountAmount;
            subtotalAfterDiscount = minimumSubtotalRule.Apply(subtotalAfterDiscount, ref notes);

            var fees = additionalFeesService.Calculate(normalizedPlanCode, normalizedPaymentMethod, subtotalAfterDiscount, includePremiumSupport);

            decimal supportFee = fees.SupportFee;
            decimal paymentFee = fees.PaymentFee;
            notes += fees.Notes;

            var taxResult = taxService.CalculateTax(subtotalAfterDiscount, supportFee, paymentFee, customer.Country);

            decimal finalAmount = taxResult.TaxBase + taxResult.TaxAmount;


            if (finalAmount < 500m)
            {
                finalAmount = 500m;
                notes += "minimum invoice amount applied; ";
            }

            var invoice = invoiceFactory.Create(customerId, normalizedPlanCode, normalizedPaymentMethod, customer, seatCount, baseAmount, discount.Amount, supportFee, paymentFee, taxResult.TaxAmount, taxResult.TaxBase + taxResult.TaxAmount, notes
            );


            billingGateway.SaveInvoice(invoice);

            if (!string.IsNullOrWhiteSpace(customer.Email))
            {
                string subject = "Subscription renewal invoice";
                string body =
                    $"Hello {customer.FullName}, your renewal for plan {normalizedPlanCode} " +
                    $"has been prepared. Final amount: {invoice.FinalAmount:F2}.";

                billingGateway.SendEmail(customer.Email, subject, body);
            }

            return invoice;
        }
    }
}
