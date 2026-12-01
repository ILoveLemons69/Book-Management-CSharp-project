using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Exceptions
{
    // Thrown when a requested book cannot be found.
    internal class BookNotFoundException : Exception
    {
        public BookNotFoundException()
            : base("The requested book was not found.")
        {
        }

        public BookNotFoundException(int bookId)
            : base($"Book with ID {bookId} was not found.")
        {
        }
    }
}