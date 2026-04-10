namespace LegacyRenewalApp;

public class MediumSeatDiscount : ISeatDiscountCalculator
{
    public bool CanHandle(int seatCount) => seatCount >= 20 && seatCount < 50;

    public DiscountResult Calculate(decimal baseAmount, int seatCount)
    {
        return new DiscountResult
        {
            Amount = baseAmount * 0.08m,
            Notes = "medium team discount; "
        };
    }
}

