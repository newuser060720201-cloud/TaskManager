using System;
using TaskManager.Core.Enums;

namespace TaskManager.Core.Models
{
    public class TaskItem
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int Priority { get; set; }
        public DateTime DueDate { get; set; }
        public Enums.TaskStatus Status { get; set; }
        public bool IsImportant { get; set; }

        public TaskItem()
        {
            Id = Guid.NewGuid();
            Status = Enums.TaskStatus.New;
            IsImportant = false;
            Priority = 2;
            Title = string.Empty;
            Description = string.Empty;
        }

        public TaskItem(string title, string description, int priority, DateTime dueDate)
            : this()
        {
            Title = title ?? string.Empty;
            Description = description ?? string.Empty;
            Priority = priority;
            DueDate = dueDate;
        }

        public bool IsOverdue()
        {
            return Status != Enums.TaskStatus.Completed && DueDate < DateTime.Now;
        }
    }
}