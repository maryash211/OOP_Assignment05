using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05.Question03
{
    internal class PushNotificationService : INotificationService
    {
        public void SendNotification(string recipient, string message)
        {
            Console.WriteLine($"Sending a Push notification to [{recipient}]: [\"{message}\"]");
        }
    }
}
