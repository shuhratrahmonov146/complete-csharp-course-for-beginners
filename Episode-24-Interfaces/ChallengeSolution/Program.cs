List<IPaymentMethod> payments = new();
payments.Add(new CreditCardPayment());
payments.Add(new PayPalPayment());

foreach (IPaymentMethod payment in payments)
{
    payment.ProcessPayment();
}
