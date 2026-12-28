using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Models;
using ToDoApp.DB.Models;

namespace ToDoApp.DB.Mappers
{
    public static class BudgetItemMapper
    {
        public static BudgetItemDbModel ToDb(this BudgetItem src) => new()
        {
            Id = src.Id,
            Name = src.Name,
            Description = src.Description,
            Date = DateTime.SpecifyKind(src.Date, DateTimeKind.Utc),
            Amount = src.Amount,
            Type = src.Type,
        };

        public static BudgetItem ToDomain(this BudgetItemDbModel db) => new()
        {
            Id = db.Id,
            Name = db.Name,
            Description = db.Description,
            Date = DateTime.SpecifyKind(db.Date, DateTimeKind.Utc),
            Amount = db.Amount,
            Type = db.Type
        };
    }
}
