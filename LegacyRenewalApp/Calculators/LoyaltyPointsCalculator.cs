namespace LegacyRenewalApp;
using System;

public class LoyaltyPointsCalculator : ILoyaltyPointsCalculator
{
    public DiscountResult Calculate(Customer customer, bool useLoyaltyPoints)
    {
        var result = new DiscountResult();

        if (!useLoyaltyPoints || customer.LoyaltyPoints <= 0)
            return result;

        int pointsToUse = customer.LoyaltyPoints > 200 
            ? 200 
            : customer.LoyaltyPoints;

        result.Amount = pointsToUse;
        result.Notes = $"loyalty points used: {pointsToUse}; ";

        return result;
    }
}

