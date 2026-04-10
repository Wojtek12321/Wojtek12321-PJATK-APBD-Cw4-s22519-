namespace LegacyRenewalApp;
using System;
public class LoyaltyDiscountCalculator
{
    public DiscountResult Calculate(int yearsWithCompany, decimal baseAmount)
    {
        var result = new DiscountResult();

        if (yearsWithCompany >= 5)
        {
            result.Amount += baseAmount * 0.07m;
            result.Notes += "long-term loyalty discount; ";
        }
        else if (yearsWithCompany >= 2)
        {
            result.Amount += baseAmount * 0.03m;
            result.Notes += "basic loyalty discount; ";
        }

        return result;
    }
}




