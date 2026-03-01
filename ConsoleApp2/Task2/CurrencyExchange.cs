using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    public class CurrencyExchange : ISubject
    {
        private List<IObserver> _observers = new List<IObserver>();
        private string _currency;
        private double _rate;

        public void SetRate(string currency, double rate)
        {
            _currency = currency;
            _rate = rate;
            Notify();
        }

        public void Subscribe(IObserver observer) { _observers.Add(observer); }
        public void Unsubscribe(IObserver observer) { _observers.Remove(observer); }
        public void Notify()
        {
            foreach (IObserver observer in _observers)
            {
                observer.Update(_currency, _rate);
            }
        }
    }

    public class BankDisplay : IObserver
    {
        public void Update(string currency, double rate) =>
            Console.WriteLine("[Табло Банка]: " + currency + " = " + rate);
    }

    public class MobileApp : IObserver
    {
        public void Update(string currency, double rate) =>
            Console.WriteLine("[Смартфон]: Новый курс " + currency + ": " + rate);
    }
}
