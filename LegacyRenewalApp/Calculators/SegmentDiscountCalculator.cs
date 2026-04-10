namespace LegacyRenewalApp;

public class SegmentDiscountCalculator
{
    public DiscountResult Calculate(string segment, bool isEducationEligible, decimal baseAmount)
    {
        var result = new DiscountResult();

        if (segment == "Silver")
        {
            result.Amount += baseAmount * 0.05m;
            result.Notes += "silver discount; ";
        }
        else if (segment == "Gold")
        {
            result.Amount += baseAmount * 0.10m;
            result.Notes += "gold discount; ";
        }
        else if (segment == "Platinum")
        {
            result.Amount += baseAmount * 0.15m;
            result.Notes += "platinum discount; ";
        }
        else if (segment == "Education" && isEducationEligible)
        {
            result.Amount += baseAmount * 0.20m;
            result.Notes += "education discount; ";
        }

        return result;
    }
}

