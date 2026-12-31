using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using ToDoApp.Core.Models;
using ToDoApp.DB.Models;

namespace ToDoApp.DB
{
    public class AppDbContext : DbContext
    {
        public DbSet<TaskItemDbModel> TaskItems { get; set; } = null!;

        public DbSet<CalendarDay> CalendarDays { get; set; }

        public DbSet<PointsHistoryDbModel> PointsHistory { get; set; }

        public DbSet<BudgetItemDbModel> Budgets { get; set; } = null!;
        public DbSet<DailyTaskItemDbModel> DailyTasks { get; set; } = null!;

        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder mb)
        {
            // (opcjonalnie) konfiguracje
            mb.Entity<TaskItemDbModel>()
              .Property(t => t.Title)
              .IsRequired()
            .HasMaxLength(200);

            mb.Entity<PointsHistoryDbModel>()
                .HasOne(p => p.TaskItem)          // nawigacja
                .WithMany()                      // TaskItem nie musi mieć kolekcji
                .HasForeignKey(p => p.TaskItemId)
                .OnDelete(DeleteBehavior.Cascade);

            mb.Entity<BudgetItemDbModel>(entity =>
            {
                entity.Property(b => b.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(b => b.Description)
                    .HasMaxLength(2000);

                entity.Property(b => b.Amount)
                    .IsRequired();

                entity.Property(b => b.Type)
                    .IsRequired();

                entity.Property(b => b.Date)
                    .HasColumnType("date")
                    .IsRequired();

                entity.HasIndex(b => b.Date);
            });

            mb.Entity<DailyTaskItemDbModel>(entity =>
            {
                entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(x => x.Description)
                    .HasMaxLength(2000);

                entity.Property(x => x.IsCompleted)
                    .IsRequired();

                entity.Property(x => x.SortOrder)
                    .IsRequired();

                entity.Property(x => x.LastCompletedDate)
                    .HasColumnType("date");

                entity.HasIndex(x => x.SortOrder);
            });
        }
    }
}
