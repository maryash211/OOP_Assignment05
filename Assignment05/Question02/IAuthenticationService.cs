using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05.Question02
{
    internal interface IAuthenticationService
    {
        public bool AuthenticateUser( string username, string password);
        public bool AuthorizeUser(string username, string role);
    }
}
