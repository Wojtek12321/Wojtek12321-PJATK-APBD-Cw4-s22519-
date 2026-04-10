namespace LegacyRenewalApp;

public interface ISeatDiscountFactory
{
    ISeatDiscountCalculator Create(int seatCount);
}