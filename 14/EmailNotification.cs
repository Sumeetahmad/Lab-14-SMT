using System;
using System.Collections.Generic;
using System.Text;

namespace FactoryDesignPattern_Lab14
{
    internal class EmailNotification : INotification
    {
        public void Send(string message)
        {
            Console.WriteLine("Email: " + message);
        }
    }
}
