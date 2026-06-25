using System;
using System.Collections.Generic;
using System.Linq;
using TaskManager.Core.Models;
using TaskManager.Core.Services;

namespace TaskManager.Tests
{
    public class TestTaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new List<TaskItem>();

        public IEnumerable<TaskItem> GetAll() => _tasks;

        public TaskItem GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);

        public void Add(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));
            _tasks.Add(task);
        }

        public void Update(TaskItem task)
        {
            var existing = GetById(task.Id);
            if (existing != null)
            {
                var index = _tasks.IndexOf(existing);
                _tasks[index] = task;
            }
        }

        public void Delete(Guid id)
        {
            var task = GetById(id);
            if (task != null)
                _tasks.Remove(task);
        }

        public void Save() { }
        public void Load() { }
    }
}