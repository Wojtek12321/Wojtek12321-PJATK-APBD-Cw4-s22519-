namespace LegacyRenewalApp;

public class TaxService : ITaxService
{
    private readonly ITaxCalculator taxCalculator;

    public TaxService(ITaxCalculator taxCalculator)
    {
        this.taxCalculator = taxCalculator;
    }

    public TaxResult CalculateTax(
        decimal subtotalAfterDiscount,
        decimal supportFee,
        decimal paymentFee,
        string country)
    {
        decimal taxBase = subtotalAfterDiscount + supportFee + paymentFee;

        decimal taxRate = taxCalculator.GetTaxRate(country);

        decimal taxAmount = taxBase * taxRate;

        return new TaxResult
        {
            TaxBase = taxBase,
            TaxAmount = taxAmount
        };
    }
}
