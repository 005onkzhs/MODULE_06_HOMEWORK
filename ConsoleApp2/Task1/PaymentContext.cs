using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class PaymentContext
    {
        private IPaymentStrategy _strategy;
        public void SetStrategy(IPaymentStrategy strategy) { _strategy = strategy; }

        public void Execute(decimal amount)
        {
            if (_strategy == null)
                Console.WriteLine("Метод оплаты не выбран!");
            else
                _strategy.Pay(amount);
        }
    }
}
