namespace LegacyRenewalApp;

public interface ILoyaltyPointsCalculator
{
    DiscountResult Calculate(Customer customer, bool useLoyaltyPoints);
}

