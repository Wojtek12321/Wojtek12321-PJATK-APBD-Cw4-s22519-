namespace LegacyRenewalApp;

public interface ISeatDiscountCalculator
{
    DiscountResult Calculate(decimal baseAmount, int seatCount);
}
