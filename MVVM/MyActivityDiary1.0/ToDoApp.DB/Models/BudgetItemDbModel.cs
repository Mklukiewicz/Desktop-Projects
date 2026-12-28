using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ToDoApp.Core.Models.TaskItem;
using ToDoApp.Core.Models;

namespace ToDoApp.DB.Models
{
    public class BudgetItemDbModel
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]

        public int Id { get; set; }

        public string Description { get; set; } = string.Empty;
        public float Amount { get; set; }
        public BudgetItemType Type { get; set; }
        public DateTime Date { get; set; } = DateTime.Now;
        public  string Name { get; set; } = string.Empty;
    }
}
