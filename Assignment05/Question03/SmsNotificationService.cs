using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05.Question03
{
    internal class SmsNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Sending an Sms to [{recipient}]: [\"{message}\"]");
        }
    }
}
