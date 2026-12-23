using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern_Lab14
{
    internal class SMSNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("SMS: " + message);
        }
    }
}
