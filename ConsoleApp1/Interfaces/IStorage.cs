using ConsoleApp1.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ConsoleApp1.Interfaces
{
    internal interface IStorage <T>
    {
        Task Save(SortedList<int, T> items);

        Task<SortedList<int, T>> Load();

        Task<bool> Delete(SortedList<int, T> items, int id);

        Task<bool> ClearFile();
    }
}
