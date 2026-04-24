using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
   public interface Factory
    {
        void pay();

    }

    public class PhonePay() : Factory
    {
        public void pay()
        {
            Console.WriteLine("Paying with PhonePay");
        }
    }

    public class Paytm() : Factory
    {
        public void pay()
        {
            Console.WriteLine("Paying with Paytm");
        }
    }


    public abstract class FactoryProducer
    {
        public abstract Factory GetFactory();
    }

    public class PhoneFactory : FactoryProducer
    {
        public override Factory GetFactory()
        {
           return new PhonePay();
        }
    }


    public class PaytmFactory : FactoryProducer
    {
        public override Factory GetFactory()
        {
            return new Paytm();
        }
    }

    public class Client
    {
        private FactoryProducer factory;
        public Client(FactoryProducer factory)
        {
            this.factory = factory;
        }

        public void MakePayment()
        {
            var fact=factory.GetFactory();
            fact.pay();
        }


    }


}
