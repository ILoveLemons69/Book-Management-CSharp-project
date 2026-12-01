using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exceptions
{
    // Thrown when a requested user cannot be found.
    internal class UserNotFoundException : Exception
    {
        public UserNotFoundException()
            : base("The requested user was not found.")
        {
        }

        public UserNotFoundException(int userId)
            : base($"User with ID {userId} was not found.")
        {
        }
    }
}