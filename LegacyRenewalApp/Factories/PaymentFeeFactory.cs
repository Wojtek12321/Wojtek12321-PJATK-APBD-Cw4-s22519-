namespace LegacyRenewalApp;
using System;
using System.Collections.Generic;
using System.Linq;

public class PaymentFeeFactory
{
    private readonly List<IPaymentFeeCalculator> _calculators;

    public PaymentFeeFactory()
    {
        _calculators = new List<IPaymentFeeCalculator>
        {
            new CardPayment(),
            new BankTransfer(),
            new Paypal(),
            new Invoice()
        };
    }

    public IPaymentFeeCalculator Create(string methodCode)
    {
        var calculator = _calculators
            .FirstOrDefault(x => x.MethodCode == methodCode);

        if (calculator == null)
            throw new ArgumentException("Unsupported payment method");

        return calculator;
    }
}
