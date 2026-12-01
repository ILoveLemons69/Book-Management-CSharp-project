using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exceptions
{
    // Thrown when there are not enough copies of a book.
    internal class InsufficientStockException : Exception
    {
        public InsufficientStockException()
            : base("There is not enough stock available.")
        {
        }

        public InsufficientStockException(
            string bookTitle,
            int available,
            int requested)
            : base(
                $"Not enough stock for '{bookTitle}'. " +
                $"Available: {available}, Requested: {requested}.")
        {
        }
    }
}