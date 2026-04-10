namespace LegacyRenewalApp;

public interface IPaymentFeeCalculator
{
    decimal Calculate(decimal subtotal, decimal supportFee);
    string MethodCode { get; }
    string Note { get; }
}
