namespace LegacyRenewalApp;

public interface ISubtotalRule
{
    decimal Apply(decimal subtotal, ref string notes);
}
