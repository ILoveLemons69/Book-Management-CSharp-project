using ConsoleApp1.Interfaces;
using ConsoleApp1.Models;
using System.Text.Json;

namespace ConsoleApp1.Helpers
{
    internal class UserJsonHelper : IStorage<User>
    {
        private static readonly string Path = System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..",
            "Saved Files",
            "SavedUsers.json"
        );

        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

        // we save users here
        public async Task Save(SortedList<int, User> users)
        {
            string? directory = System.IO.Path.GetDirectoryName(Path);

            if (directory != null)
            {
                Directory.CreateDirectory(directory);
            }

            string json = JsonSerializer.Serialize(users, Options);

            await File.WriteAllTextAsync(Path, json);
        }

        // we load users here
        public async Task<SortedList<int, User>> Load()
        {
            if (!File.Exists(Path))
            {
                return new SortedList<int, User>();
            }

            string json = await File.ReadAllTextAsync(Path);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new SortedList<int, User>();
            }

            return JsonSerializer.Deserialize<SortedList<int, User>>(
                json, Options
            ) ?? new SortedList<int, User>();
        }

        // we delete users here
        public async Task<bool> Delete(
            SortedList<int, User> users, int id)
        {
            if (!users.Remove(id))
            {
                return false;
            }

            await Save(users);

            return true;
        }

        // we can delete all users here
        public async Task<bool> ClearFile()
        {
            await File.WriteAllTextAsync(Path, string.Empty);

            return true;
        }

        public async Task<bool> Update(SortedList<int, User> users, User? data)
        {
            if (data == null)
            {
                return false;
            }

            if (!users.ContainsKey(data.Id))
            {
                return false;
            }

            users[data.Id] = data;

            await Save(users);

            return true;
        }
    }
}