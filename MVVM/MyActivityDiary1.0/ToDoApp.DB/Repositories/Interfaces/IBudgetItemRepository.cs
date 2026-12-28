using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.DB.Models;

namespace ToDoApp.DB.Repositories.Interfaces
{
    public interface IBudgetItemRepository
    {
        Task<IEnumerable<BudgetItemDbModel>> GetAllAsync();
        Task<BudgetItemDbModel?> GetByIdAsync(int id);
        Task<IEnumerable<BudgetItemDbModel>> GetByMonthAsync(
            int year, int month);

        Task<BudgetItemDbModel> AddAsync(BudgetItemDbModel item);

        Task UpdateAsync(BudgetItemDbModel item);

        Task<bool> DeleteAsync(int id);
    }
}
