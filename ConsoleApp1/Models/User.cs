using ConsoleApp1.Enums;

namespace ConsoleApp1.Models
{
    internal class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string PasswordSalt { get; set; } = string.Empty;
        public UserRole Role { get; set; } = UserRole.User;
        public decimal Balance { get; set; } = 0m;

        public User()
        {

        }

        public User(int id, string username, string passwordHash,
            string passwordSalt, UserRole role)
        {
            Id = id;
            Username = username;
            PasswordHash = passwordHash;
            PasswordSalt = passwordSalt;
            Role = role;
        }

        public override string ToString()
        {
            return $"[{Id}] {Username} - {Role}";
        }
    }
}
