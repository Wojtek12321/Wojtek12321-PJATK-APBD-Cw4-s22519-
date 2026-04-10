namespace LegacyRenewalApp;

public class DiscountService : IDiscountService
{
    private readonly ISeatDiscountFactory seatFactory;
    private readonly SegmentDiscountCalculator segmentCalculator;
    private readonly LoyaltyDiscountCalculator loyaltyCalculator;
    private readonly LoyaltyPointsCalculator pointsCalculator;

    public DiscountService(
        ISeatDiscountFactory seatFactory,
        SegmentDiscountCalculator segmentCalculator,
        LoyaltyDiscountCalculator loyaltyCalculator,
        LoyaltyPointsCalculator pointsCalculator)
    {
        this.seatFactory = seatFactory;
        this.segmentCalculator = segmentCalculator;
        this.loyaltyCalculator = loyaltyCalculator;
        this.pointsCalculator = pointsCalculator;
    }

    public DiscountResult CalculateDiscount(
        Customer customer,
        SubscriptionPlan plan,
        int seatCount,
        decimal baseAmount,
        bool useLoyaltyPoints)
    {
        var seatCalculator = seatFactory.Create(seatCount);

        var seatResult = seatCalculator.Calculate(baseAmount, seatCount);
        var segmentResult = segmentCalculator.Calculate(customer.Segment, plan.IsEducationEligible, baseAmount);
        var loyaltyResult = loyaltyCalculator.Calculate(customer.YearsWithCompany, baseAmount);
        var pointsResult = pointsCalculator.Calculate(customer, useLoyaltyPoints);

        return new DiscountResult
        {
            Amount = seatResult.Amount + segmentResult.Amount + loyaltyResult.Amount + pointsResult.Amount,
            Notes = seatResult.Notes + segmentResult.Notes + loyaltyResult.Notes + pointsResult.Notes
        };
    }
}
