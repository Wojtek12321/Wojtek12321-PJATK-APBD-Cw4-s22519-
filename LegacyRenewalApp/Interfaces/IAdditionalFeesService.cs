namespace LegacyRenewalApp;

public interface IAdditionalFeesService
{
    AdditionalFeesResult Calculate(
        string planCode,
        string paymentMethod,
        decimal subtotalAfterDiscount,
        bool includePremiumSupport);
}
