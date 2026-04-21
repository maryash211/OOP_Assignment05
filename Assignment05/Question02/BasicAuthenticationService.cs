using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment05.Question02
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        const string ValidUsername = "ImAPotato";
        const string ValidPassword = "password123";
        const string ValidRole = "Admin";

        public bool AuthenticateUser(string username, string password)
        {
            if (username.ToLower() == ValidUsername.ToLower())
            {
                if (password == ValidPassword)
                {
                    return true;
                }
            }
            return false;
        }

        public bool AuthorizeUser(string username, string role)
        {
            if (username.ToLower() == ValidUsername.ToLower())
            {
                if (role.ToLower() == ValidRole.ToLower())
                {
                    return true;
                }
            }
            return false;
        }
    }
}
