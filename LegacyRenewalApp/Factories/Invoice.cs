namespace LegacyRenewalApp;

public class Invoice : IPaymentFeeCalculator
{
    public string MethodCode => "INVOICE";
    public string Note => "invoice payment; ";

    public decimal Calculate(decimal subtotal, decimal supportFee)
    {
        return 0m;
    }
}
