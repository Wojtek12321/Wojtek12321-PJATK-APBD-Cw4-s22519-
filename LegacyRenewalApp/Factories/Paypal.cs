namespace LegacyRenewalApp;

public class Paypal : IPaymentFeeCalculator
{
    public string MethodCode => "PAYPAL";
    public string Note => "paypal fee; ";

    public decimal Calculate(decimal subtotal, decimal supportFee)
    {
        return (subtotal + supportFee) * 0.035m;
    }
}
