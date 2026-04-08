namespace LegacyRenewalApp
{
    public interface IDiscountCalculator
    {
        (decimal Amount, string Notes) CalculateDiscount(Customer customer, SubscriptionPlan plan, int seatCount, decimal baseAmount, bool useLoyaltyPoints);
    }
}