using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.DB.Models;

namespace ToDoApp.DB.Repositories.Interfaces
{
    public interface IDailyTaskItemRepository
    {
        Task<IEnumerable<DailyTaskItemDbModel>> GetAllAsync();

        Task<DailyTaskItemDbModel?> GetByIdAsync(int id);

        Task<DailyTaskItemDbModel> AddAsync(
            DailyTaskItemDbModel item);

        Task UpdateAsync(DailyTaskItemDbModel item);

        Task<bool> DeleteAsync(int id);

        Task UpdateSortOrderAsync(
            IEnumerable<DailyTaskItemDbModel> items);

        Task ResetCompletedTasksAsync(DateTime currentDate);
    }
}
