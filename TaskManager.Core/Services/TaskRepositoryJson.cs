using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using TaskManager.Core.Models;

namespace TaskManager.Core.Services
{
    public class TaskRepositoryJson : ITaskRepository
    {
        private readonly string _filePath;
        private List<TaskItem> _tasks;

        public TaskRepositoryJson(string filePath = "tasks.json")
        {
            _filePath = filePath;
            _tasks = new List<TaskItem>();
            Load();
        }

        public IEnumerable<TaskItem> GetAll() => _tasks;

        public TaskItem GetById(Guid id) => _tasks.FirstOrDefault(t => t.Id == id);

        public void Add(TaskItem task)
        {
            if (task == null)
                throw new ArgumentNullException(nameof(task));
            _tasks.Add(task);
            Save();
        }

        public void Update(TaskItem task)
        {
            var existing = GetById(task.Id);
            if (existing != null)
            {
                var index = _tasks.IndexOf(existing);
                _tasks[index] = task;
                Save();
            }
        }

        public void Delete(Guid id)
        {
            var task = GetById(id);
            if (task != null)
            {
                _tasks.Remove(task);
                Save();
            }
        }

        public void Save()
        {
            var json = JsonConvert.SerializeObject(_tasks, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }

        public void Load()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    var json = File.ReadAllText(_filePath);
                    _tasks = JsonConvert.DeserializeObject<List<TaskItem>>(json) ?? new List<TaskItem>();
                }
                catch
                {
                    _tasks = new List<TaskItem>();
                }
            }
            else
            {
                _tasks = new List<TaskItem>();
            }
        }
    }
}