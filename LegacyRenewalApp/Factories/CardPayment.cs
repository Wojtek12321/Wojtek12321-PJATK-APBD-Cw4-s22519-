namespace LegacyRenewalApp;

public class CardPayment : IPaymentFeeCalculator
{
    public string MethodCode => "CARD";
    public string Note => "card payment fee; ";

    public decimal Calculate(decimal subtotal, decimal supportFee)
    {
        return (subtotal + supportFee) * 0.02m;
    }
}
