namespace LegacyRenewalApp;

public class AdditionalFeesService : IAdditionalFeesService
{
    private readonly SupportFeeCalculator supportCalculator;
    private readonly PaymentFeeFactory paymentFeeFactory;

    public AdditionalFeesService(
        SupportFeeCalculator supportCalculator,
        PaymentFeeFactory paymentFeeFactory)
    {
        this.supportCalculator = supportCalculator;
        this.paymentFeeFactory = paymentFeeFactory;
    }

    public AdditionalFeesResult Calculate(
        string planCode,
        string paymentMethod,
        decimal subtotalAfterDiscount,
        bool includePremiumSupport)
    {
        var result = new AdditionalFeesResult();
        string notes = "";

        result.SupportFee = supportCalculator.Calculate(planCode, includePremiumSupport);

        if (result.SupportFee > 0)
            notes += "premium support included; ";

        var paymentCalculator = paymentFeeFactory.Create(paymentMethod);

        result.PaymentFee = paymentCalculator.Calculate(subtotalAfterDiscount, result.SupportFee);
        notes += paymentCalculator.Note;

        result.Notes = notes;

        return result;
    }
}
