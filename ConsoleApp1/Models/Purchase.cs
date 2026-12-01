using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Models
{
    internal class Purchase
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime PurchaseDate { get; set; }

        public Purchase()
        {

        }

        public Purchase(
            int id,
            User user,
            Books book,
            int quantity)
        {
            Id = id;

            UserId = user.Id;
            Username = user.Username;

            BookId = book.Id;
            BookTitle = book.Title;

            Quantity = quantity;
            UnitPrice = book.Price;
            TotalPrice = book.Price * quantity;

            PurchaseDate = DateTime.Now;
        }
    }
}