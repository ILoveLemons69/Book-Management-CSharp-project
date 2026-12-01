using System;
using System.Collections.Generic;
using System.Text;
using ConsoleApp1.Interfaces;
using ConsoleApp1.Models;
using System.Text.Json;

namespace ConsoleApp1.Helpers
{
    internal class PurchaseJsonHelper : IStorage<Purchase>
    {
        private static readonly string Path = System.IO.Path.Combine(
            AppContext.BaseDirectory,
            "..", "..", "..",
            "Saved Files",
            "SavedPurchases.json"
        );

        private static readonly JsonSerializerOptions Options =
            new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

        // purchases are saved here
        public async Task Save(
            SortedList<int, Purchase> purchases)
        {
            string? directory =
                System.IO.Path.GetDirectoryName(Path);

            if (directory != null)
                Directory.CreateDirectory(directory);

            string json = JsonSerializer.Serialize(
                purchases, Options);

            await File.WriteAllTextAsync(Path, json);
        }

        // purchases are loaded here
        public async Task<SortedList<int, Purchase>> Load()
        {
            if (!File.Exists(Path))
                return new SortedList<int, Purchase>();

            string json = await File.ReadAllTextAsync(Path);

            if (string.IsNullOrWhiteSpace(json))
                return new SortedList<int, Purchase>();

            return JsonSerializer.Deserialize<SortedList<int, Purchase>>(
                json, Options
            ) ?? new SortedList<int, Purchase>();
        }

        // purchases are deleted here
        public async Task<bool> Delete(
            SortedList<int, Purchase> purchases,
            int id)
        {
            if (!purchases.Remove(id))
                return false;

            await Save(purchases);

            return true;
        }

        // we can clear all purchases here
        public async Task<bool> ClearFile()
        {
            await File.WriteAllTextAsync(Path, string.Empty);

            return true;
        }
    }
}
