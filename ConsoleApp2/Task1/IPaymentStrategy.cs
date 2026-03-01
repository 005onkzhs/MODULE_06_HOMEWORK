using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public interface IPaymentStrategy
    {
        void Pay(decimal amount);
    }

    public class CreditCardPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine("Оплата " + amount.ToString("C") + " произведена через: БАНКОВСКУЮ КАРТУ.");
        }
    }

    public class PayPalPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine("Оплата " + amount.ToString("C") + " произведена через: PAYPAL.");
        }
    }

    public class CryptoPayment : IPaymentStrategy
    {
        public void Pay(decimal amount)
        {
            Console.WriteLine("Оплата " + amount.ToString("C") + " произведена через: КРИПТОВАЛЮТУ (Bitcoin).");
        }
    }
}
