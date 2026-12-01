using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exceptions
{
    // Thrown when a user does not have enough money.
    internal class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException()
            : base("Insufficient account balance.")
        {
        }

        public InsufficientBalanceException(
            decimal balance,
            decimal requiredAmount)
            : base(
                $"Insufficient balance. Available: {balance:F2}, " +
                $"Required: {requiredAmount:F2}.")
        {
        }
    }
}