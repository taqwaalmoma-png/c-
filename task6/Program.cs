using HelloWorld;
using System;
namespace HelloWorld
{
    class notification {

        protected string message;
        public notification(string message)
        {
            this.message = message;
        }
        public virtual void send() { Console.WriteLine("the message sent successfully !"); }
        public virtual void preview() { Console.WriteLine("the message was delivered"); }
    }
    class  PushNotification: notification {
     
    }
    class  EmailNotification: notification{
    
    }
    class  SMSNotification: notification { 
    
    }
    class Program
    {
        static void Main(string[] args)
        {
            notification push_n = new PushNotification();

            notification email_n = new EmailNotification();

            notification sms_n = new SMSNotification();

            push_n.preview();
            email_n.send();
            sms_n.send();
            push_n.send();
            email_n.preview();
            sms_n.preview();

        }
    }

          
}