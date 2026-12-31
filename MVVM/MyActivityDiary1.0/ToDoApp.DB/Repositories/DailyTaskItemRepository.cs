using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ToDoApp.DB.Models;
using ToDoApp.DB.Repositories.Interfaces;

namespace ToDoApp.DB.Repositories
{
    public class DailyTaskItemRepository
        : IDailyTaskItemRepository
    {
        private readonly AppDbContext _context;

        public DailyTaskItemRepository(AppDbContext context)
        {
            _context = context;
        }

        // Pobieranie wszystkich zadań
        public async Task<IEnumerable<DailyTaskItemDbModel>>
            GetAllAsync()
        {
            return await _context.DailyTasks
                .AsNoTracking()
                .OrderBy(x => x.SortOrder)
                .ThenBy(x => x.Id)
                .ToListAsync();
        }

        // Pobieranie zadania według ID
        public async Task<DailyTaskItemDbModel?>
            GetByIdAsync(int id)
        {
            return await _context.DailyTasks
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        // Dodawanie zadania
        public async Task<DailyTaskItemDbModel>
            AddAsync(DailyTaskItemDbModel item)
        {
            await _context.DailyTasks.AddAsync(item);

            await _context.SaveChangesAsync();

            return item;
        }

        // Aktualizacja zadania
        public async Task UpdateAsync(
            DailyTaskItemDbModel item)
        {
            var existingItem = await _context.DailyTasks
                .FindAsync(item.Id);

            if (existingItem == null)
            {
                throw new KeyNotFoundException(
                    $"Nie znaleziono zadania o ID {item.Id}.");
            }

            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
            existingItem.IsCompleted = item.IsCompleted;
            existingItem.SortOrder = item.SortOrder;
            existingItem.LastCompletedDate =
                item.LastCompletedDate;

            await _context.SaveChangesAsync();
        }

        // Usuwanie zadania
        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.DailyTasks
                .FindAsync(id);

            if (item == null)
                return false;

            _context.DailyTasks.Remove(item);

            await _context.SaveChangesAsync();

            return true;
        }

        // Aktualizacja kolejności zadań
        public async Task UpdateSortOrderAsync(
            IEnumerable<DailyTaskItemDbModel> items)
        {
            var updatedItems = items.ToDictionary(
                x => x.Id,
                x => x.SortOrder);

            var ids = updatedItems.Keys.ToList();

            var existingItems = await _context.DailyTasks
                .Where(x => ids.Contains(x.Id))
                .ToListAsync();

            if (existingItems.Count != updatedItems.Count)
            {
                throw new KeyNotFoundException(
                    "Nie znaleziono wszystkich zadań.");
            }

            foreach (var item in existingItems)
            {
                item.SortOrder = updatedItems[item.Id];
            }

            await _context.SaveChangesAsync();
        }

        // Reset zadań z poprzednich dni
        public async Task ResetCompletedTasksAsync(
            DateTime currentDate)
        {
            DateTime today = currentDate.Date;

            var completedTasks = await _context.DailyTasks
                .Where(x => x.IsCompleted &&
                    (x.LastCompletedDate == null ||
                     x.LastCompletedDate < today))
                .ToListAsync();

            if (completedTasks.Count == 0)
                return;

            foreach (var task in completedTasks)
            {
                task.IsCompleted = false;
            }

            await _context.SaveChangesAsync();
        }
    }
}
