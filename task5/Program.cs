using System;
namespace HelloWorld
{

    class payment {

        decimal amount;
        string currency;

        public payment() {

            this.amount = 0.00;
            this.currency = "not determined";
                
                }
        public virtual void ProcessPayment() {

            Console.WriteLine("payment is done ");
        
        }
        public void pay(decimal a) { 
        
            amount = a;
            Console.WriteLine($"Amount: {amount}");

        }

        public void pay(decimal a, string c)
        {

            amount = a;
            currency = c;
            Console.WriteLine($"Amount: {amount} {currency}");

        }

    }
    class Cash : payment {
         public Cash(){
           

        
         }
        public override void ProcessPayment()
        {
            Console.WriteLine("Cash payment is done");
        }
    }

    class CreditCard : payment {
        int securityCode;
        public CreditCard(int securityCode)
        {

            this.securityCode = securityCode;
        }
        public override void ProcessPayment()
        {
            Console.WriteLine("Credit card payment is done");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            payment cash = new Cash();

            payment card = new CreditCard(123);

            cash.ProcessPayment();
            card.ProcessPayment();

            cash.pay(100);
            card.pay(250, "JOD");
        }
    }
}