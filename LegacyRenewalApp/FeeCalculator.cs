using System;

namespace LegacyRenewalApp
{
    public class FeeCalculator : IFeeCalculator
    {
        public (decimal Fee, string Notes) CalculateSupportFee(string planCode, bool includePremiumSupport)
        {
            if (!includePremiumSupport) return (0m, string.Empty);

            decimal supportFee = planCode switch
            {
                "START" => 250m,
                "PRO" => 400m,
                "ENTERPRISE" => 700m,
                _ => 0m
            };

            return (supportFee, "premium support included; ");
        }

        public (decimal Fee, string Notes) CalculatePaymentFee(string paymentMethod, decimal subtotal)
        {
            return paymentMethod switch
            {
                "CARD" => (subtotal * 0.02m, "card payment fee; "),
                "BANK_TRANSFER" => (subtotal * 0.01m, "bank transfer fee; "),
                "PAYPAL" => (subtotal * 0.035m, "paypal fee; "),
                "INVOICE" => (0m, "invoice payment; "),
                _ => throw new ArgumentException("Unsupported payment method")
            };
        }
    }
}