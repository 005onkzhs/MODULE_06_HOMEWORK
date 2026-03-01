using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            // ТЕСТ ЗАДАЧИ 1 (СТРАТЕГИЯ)

            PaymentContext paymentSystem = new PaymentContext();

            Console.WriteLine("Выбираем PayPal...");
            paymentSystem.SetStrategy(new PayPalPayment());
            paymentSystem.Execute(1500.50m);

            Console.WriteLine("Переключаемся на Криптовалюту...");
            paymentSystem.SetStrategy(new CryptoPayment());
            paymentSystem.Execute(0.005m);


            // ТЕСТ ЗАДАЧИ 2 (НАБЛЮДАТЕЛЬ)

            CurrencyExchange exchange = new CurrencyExchange();

            BankDisplay display = new BankDisplay();
            MobileApp mobile = new MobileApp();

            exchange.Subscribe(display);
            exchange.Subscribe(mobile);

            exchange.SetRate("USD", 92.4);

            Console.WriteLine("Отписываем мобильное приложение...");
            exchange.Unsubscribe(mobile);

            exchange.SetRate("EUR", 100.1);

            Console.WriteLine("\nВсе задачи выполнены. Нажмите клавишу...");
            Console.ReadKey();
        }
    }
}

