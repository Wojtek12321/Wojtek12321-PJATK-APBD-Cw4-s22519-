namespace LegacyRenewalApp;

public interface ITaxService
{
    TaxResult CalculateTax(
        decimal subtotalAfterDiscount,
        decimal supportFee,
        decimal paymentFee,
        string country);
}

