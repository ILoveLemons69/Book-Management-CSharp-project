using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Helpers;
using ConsoleApp1.Interfaces;
using ConsoleApp1.Exceptions;

namespace ConsoleApp1.Models
{
    internal class PurchaseManager
    {
        public static SortedList<int, Purchase> PurchasesList = new SortedList<int, Purchase>();

        private readonly IStorage<Purchase> _purchaseStorage = new PurchaseJsonHelper();

        private readonly JsonHelper _bookStorage = new JsonHelper();
        private readonly UserJsonHelper _userStorage = new UserJsonHelper();

        // Load Purchases from JSON
        public async Task LoadPurchases()
        {
            PurchasesList = await _purchaseStorage.Load();
        }

        // Buy Books here
        public async Task<bool> BuyBook(
            User user,
            int bookId,
            int quantity)
        {
            if (quantity <= 0)
            {
                return false;
            }

            if (!BookManager.BooksList.TryGetValue(
                bookId, out Books? book))
            {
                throw new BookNotFoundException(bookId);
            }

            if (book.Quantity < quantity)
            {
                throw new InsufficientStockException(book.Title, book.Quantity, quantity);
            }

            decimal totalPrice = book.Price * quantity;

            if (user.Balance < totalPrice)
            {
                throw new InsufficientBalanceException(user.Balance, book.Price * quantity);
            }

            int purchaseId = PurchasesList.Count > 0
                ? PurchasesList.Keys.Max() + 1
                : 1;

            Purchase purchase = new Purchase(
                purchaseId,
                user,
                book,
                quantity
            );

            book.Quantity -= quantity;
            user.Balance -= totalPrice;

            PurchasesList.Add(purchaseId, purchase);

            await _bookStorage.Save(BookManager.BooksList);
            await _purchaseStorage.Save(PurchasesList);
            await _userStorage.Save(UserManager.UsersList);

            return true;
        }

        // Show a specific User Book Purchase History
        public IEnumerable<Purchase> GetUserPurchases(int userId)
        {
            return PurchasesList.Values.Where(
                purchase => purchase.UserId == userId
            );
        }

        // Show User Purchased Books History
        public IEnumerable<Purchase> GetAllPurchases()
        {
            return PurchasesList.Values;
        }
    }
}
