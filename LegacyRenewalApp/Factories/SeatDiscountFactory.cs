namespace LegacyRenewalApp;
using System; 

public class SeatDiscountFactory : ISeatDiscountFactory
{
    public ISeatDiscountCalculator Create(int seatCount)
    {
        return seatCount switch
        {
            >= 50 => new LargeSeatDiscount(),
            >= 20 => new MediumSeatDiscount(),
            >= 10 => new SmallSeatDiscount(),
            _ => throw new ArgumentException("No discount available")
        };
    }
}
