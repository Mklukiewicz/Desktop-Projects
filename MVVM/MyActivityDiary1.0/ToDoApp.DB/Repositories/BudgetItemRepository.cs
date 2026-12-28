using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.DB.Models;
using ToDoApp.DB.Repositories.Interfaces;

namespace ToDoApp.DB.Repositories
{
    public class BudgetItemRepository: IBudgetItemRepository
    {
        private readonly AppDbContext _context;

        public BudgetItemRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BudgetItemDbModel>> GetAllAsync()
        {
            return await _context.Budgets
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<BudgetItemDbModel?> GetByIdAsync(int id)
        {
            return await _context.Budgets.FindAsync(id);
        }

        // Pobranie pozycji wybranego miesiąca
        public async Task<IEnumerable<BudgetItemDbModel>> GetByMonthAsync(int year, int month)
        {
           DateTime startDate = new DateTime(year, month, 1);
           DateTime endDate = startDate.AddMonths(1);

           return await _context.Budgets
           .AsNoTracking()
           .Where(b => b.Date >= startDate &&
                             b.Date < endDate)
                            .OrderBy(b => b.Date)
                            .ToListAsync();
        }

        // Dodawanie pozycji
        public async Task<BudgetItemDbModel> AddAsync(
            BudgetItemDbModel item)
        {
            await _context.Budgets.AddAsync(item);

            await _context.SaveChangesAsync();

            return item;
        }

        // Aktualizacja pozycji
        public async Task UpdateAsync(BudgetItemDbModel item)
        {
            var existingItem = await _context.Budgets
                .FindAsync(item.Id);

            if (existingItem == null)
            {
                throw new KeyNotFoundException(
                    $"Nie znaleziono pozycji o ID {item.Id}.");
            }

            existingItem.Name = item.Name;
            existingItem.Description = item.Description;
            existingItem.Amount = item.Amount;
            existingItem.Type = item.Type;
            existingItem.Date = item.Date;

            await _context.SaveChangesAsync();
        }

        // Usuwanie pozycji
        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.Budgets.FindAsync(id);

            if (item == null)
                return false;

            _context.Budgets.Remove(item);

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
