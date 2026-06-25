using System;
using System.Collections.Generic;
using System.Linq;
using TaskManager.Core.Enums;
using TaskManager.Core.Models;

namespace TaskManager.Core.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public void AddTask(string title, string description, int priority, DateTime dueDate, bool isImportant = false)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название не может быть пустым", nameof(title));

            if (priority < 1 || priority > 3)
                throw new ArgumentException("Приоритет должен быть от 1 до 3", nameof(priority));

            if (dueDate < DateTime.Now.Date)
                throw new ArgumentException("Дата не может быть в прошлом", nameof(dueDate));

            var task = new TaskItem(title, description, priority, dueDate)
            {
                IsImportant = isImportant
            };
            _repository.Add(task);
        }

        public IEnumerable<TaskItem> GetAllTasks() => _repository.GetAll();

        public IEnumerable<TaskItem> GetTasksByStatus(Enums.TaskStatus status)
        {
            return _repository.GetAll().Where(t => t.Status == status);
        }

        public IEnumerable<TaskItem> SearchTasks(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return _repository.GetAll();

            var lowerTerm = searchTerm.ToLower();
            return _repository.GetAll().Where(t =>
                t.Title.ToLower().Contains(lowerTerm) ||
                t.Description.ToLower().Contains(lowerTerm));
        }

        public void UpdateTask(Guid id, string title, string description, int priority,
                               DateTime dueDate, Enums.TaskStatus status, bool isImportant)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Название не может быть пустым", nameof(title));

            if (priority < 1 || priority > 3)
                throw new ArgumentException("Приоритет должен быть от 1 до 3", nameof(priority));

            var task = _repository.GetById(id);
            if (task == null)
                throw new ArgumentException($"Задача {id} не найдена", nameof(id));

            task.Title = title;
            task.Description = description;
            task.Priority = priority;
            task.DueDate = dueDate;
            task.Status = status;
            task.IsImportant = isImportant;
            _repository.Update(task);
        }

        public void DeleteTask(Guid id) => _repository.Delete(id);

        public IEnumerable<TaskItem> GetTasksSortedByPriority()
        {
            return _repository.GetAll().OrderByDescending(t => t.Priority);
        }

        public IEnumerable<TaskItem> GetTasksSortedByDueDate()
        {
            return _repository.GetAll().OrderBy(t => t.DueDate);
        }

        public TaskStatistics GetStatistics()
        {
            var allTasks = _repository.GetAll();
            return new TaskStatistics
            {
                TotalTasks = allTasks.Count(),
                CompletedTasks = allTasks.Count(t => t.Status == Enums.TaskStatus.Completed),
                OverdueTasks = allTasks.Count(t => t.IsOverdue()),
                ImportantTasks = allTasks.Count(t => t.IsImportant)
            };
        }
    }

    public class TaskStatistics
    {
        public int TotalTasks { get; set; }
        public int CompletedTasks { get; set; }
        public int OverdueTasks { get; set; }
        public int ImportantTasks { get; set; }
        public double CompletionRate => TotalTasks > 0 ? (double)CompletedTasks / TotalTasks * 100 : 0;
    }
}