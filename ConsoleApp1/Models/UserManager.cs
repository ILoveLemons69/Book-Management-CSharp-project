using ConsoleApp1.Enums;
using ConsoleApp1.Helpers;
using ConsoleApp1.Interfaces;
using System.Security.Cryptography;

namespace ConsoleApp1.Models
{
    internal class UserManager
    {
        public static SortedList<int, User> UsersList =
            new SortedList<int, User>();

        public static IStorage<User> UserStorage =
            new UserJsonHelper();

        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        // Load users from JSON
        public async Task LoadUsers()
        {
            UsersList = await UserStorage.Load();
        }

        // Hash password and generate salt
        private static string HashPassword(
            string password, out string saltString)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            saltString = Convert.ToBase64String(salt);

            return Convert.ToBase64String(hash);
        }

        // Verify password
        private static bool VerifyPassword(
            string password, User user)
        {
            byte[] salt = Convert.FromBase64String(
                user.PasswordSalt);

            byte[] originalHash = Convert.FromBase64String(
                user.PasswordHash);

            byte[] enteredHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return CryptographicOperations.FixedTimeEquals(
                originalHash,
                enteredHash
            );
        }

        // Register a new user
        public async Task<bool> Register(string username, string password, UserRole role)
        {
            username = username.Trim();

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                return false;
            }

            if (role != UserRole.Admin && role != UserRole.User)
            {
                return false;
            }

            bool usernameExists = UsersList.Values.Any(
                user => user.Username.Equals(
                    username,
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (usernameExists)
                return false;

            string hash = HashPassword(password, out string salt);

            int id = UsersList.Count > 0
                ? UsersList.Keys.Max() + 1
                : 1;

            User user = new User(
                id,
                username,
                hash,
                salt,
                role
            );

            UsersList.Add(id, user);

            await UserStorage.Save(UsersList);

            return true;
        }

        // Login
        public User? Login(string username, string password)
        {
            User? user = UsersList.Values.FirstOrDefault(
                user => user.Username.Equals(
                    username.Trim(),
                    StringComparison.OrdinalIgnoreCase
                )
            );

            if (user == null)
                return null;

            return VerifyPassword(password, user)
                ? user
                : null;
        }

        // DEPOSIT MONEY
        public async Task<bool> Deposit(int userId, decimal amount)
        {
            if (amount <= 0)
                return false;

            if (!UsersList.TryGetValue(userId, out User? user))
                return false;

            user.Balance += amount;

            await UserStorage.Save(UsersList);

            return true;
        }

        // WITHDRAW MONEY
        public async Task<bool> Withdraw(int userId, decimal amount)
        {
            if (amount <= 0)
                return false;

            if (!UsersList.TryGetValue(userId, out User? user))
                return false;

            if (user.Balance < amount)
                return false;

            user.Balance -= amount;

            await UserStorage.Save(UsersList);

            return true;
        }

        public static async Task DeleteUsers(int id)
        {
            bool deleted = await UserStorage.Delete(UsersList, id);

            if (deleted)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("\nUser deleted successfully!\n");
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\nUser with this ID was not found!\n");
            }

            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
