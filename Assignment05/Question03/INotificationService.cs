using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05.Question03
{
    internal interface INotificationService
    {
        public void SendNotification(string recipient, string message);
    }
}
