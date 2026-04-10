namespace LegacyRenewalApp;

public class LargeSeatDiscount : ISeatDiscountCalculator
{
    public bool CanHandle(int seatCount) => seatCount >= 50;

    public DiscountResult Calculate(decimal baseAmount, int seatCount)
    {
        return new DiscountResult
        {
            Amount = baseAmount * 0.12m,
            Notes = "large team discount; "
        };
    }
}

