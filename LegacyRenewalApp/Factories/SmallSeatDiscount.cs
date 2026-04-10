namespace LegacyRenewalApp;

public class SmallSeatDiscount : ISeatDiscountCalculator
{
    public bool CanHandle(int seatCount) => seatCount >= 10 && seatCount < 20;

    public DiscountResult Calculate(decimal baseAmount, int seatCount)
    {
        return new DiscountResult
        {
            Amount = baseAmount * 0.04m,
            Notes = "small team discount; "
        };
    }
}

