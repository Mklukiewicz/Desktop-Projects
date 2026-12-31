using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Models;
using ToDoApp.DB.Models;

namespace ToDoApp.DB.Mappers
{
    public static class DailyTaskItemMapper
    {
        public static DailyTaskItemDbModel ToDb(
            this DailyTaskItem src) => new()
            {
                Id = src.Id,
                Name = src.Name,
                Description = src.Description,
                IsCompleted = src.IsCompleted,
                SortOrder = src.SortOrder,
                LastCompletedDate = src.LastCompletedDate
            };

        public static DailyTaskItem ToDomain(
            this DailyTaskItemDbModel db) => new()
            {
                Id = db.Id,
                Name = db.Name,
                Description = db.Description,
                IsCompleted = db.IsCompleted,
                SortOrder = db.SortOrder,
                LastCompletedDate = db.LastCompletedDate
            };
    }
}
