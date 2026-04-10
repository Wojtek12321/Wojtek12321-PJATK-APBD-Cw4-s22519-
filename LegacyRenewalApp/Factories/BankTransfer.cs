namespace LegacyRenewalApp;

public class BankTransfer : IPaymentFeeCalculator
{
    public string MethodCode => "BANK_TRANSFER";
    public string Note => "bank transfer fee; ";

    public decimal Calculate(decimal subtotal, decimal supportFee)
    {
        return (subtotal + supportFee) * 0.01m;
    }
}
