namespace LegacyRenewalApp;

public class MinimumSubtotalRule : ISubtotalRule
{
    public decimal Apply(decimal subtotal, ref string notes)
    {
        if (subtotal < 300m)
        {
            notes += "minimum discounted subtotal applied; ";
            return 300m;
        }

        return subtotal;
    }
}
