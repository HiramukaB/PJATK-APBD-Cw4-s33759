namespace LegacyRenewalApp
{
    public interface IFeeCalculator
    {
        (decimal Fee, string Notes) CalculateSupportFee(string planCode, bool includePremiumSupport);
        (decimal Fee, string Notes) CalculatePaymentFee(string paymentMethod, decimal subtotal);
    }
}