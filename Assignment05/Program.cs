using Assignment05.Question01;
using Assignment05.Question03;
using System;

namespace Assignment05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 01

            //Rectangle rectangle = new Rectangle();
            //rectangle.Length = 5;
            //rectangle.width = 3;
            //rectangle.DisplayShapeInfo();

            //Circle circle = new Circle()
            //{
            //    Radius = 4
            //};
            //circle.DisplayShapeInfo();

            #endregion


            #region Question 02

            //IAuthenticationService authService = new BasicAuthenticationService();

            ////authorized
            //Console.WriteLine(authService.AuthenticateUser("ImAPotato", "password123"));
            //Console.WriteLine(authService.AuthorizeUser("imapotato", "admin"));

            ////unauthorized 
            //Console.WriteLine(authService.AuthenticateUser("ImnotPotato", "password123"));
            //Console.WriteLine(authService.AuthenticateUser("ImAPotato", "123"));
            //Console.WriteLine(authService.AuthorizeUser("potato", "admin"));
            //Console.WriteLine(authService.AuthorizeUser("imapotato", "user"));

            #endregion


            #region Question03

            //INotificationService email = new EmailNotificationService();
            //email.SendNotification("Mariam", "Hey, this is an email");

            //INotificationService pushnotification = new PushNotificationService();
            //pushnotification.SendNotification("Ahmed", "This is a push notification");

            //INotificationService Sms = new SmsNotificationService();
            //Sms.SendNotification("Sarah", "Hi,This is an SMS");



            #endregion
        }
    }
}