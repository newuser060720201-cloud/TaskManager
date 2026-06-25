using System;
using System.Collections.Generic;
using TaskManager.Core.Models;

namespace TaskManager.Core.Services
{
    public interface ITaskRepository
    {
        IEnumerable<TaskItem> GetAll();
        TaskItem GetById(Guid id);
        void Add(TaskItem task);
        void Update(TaskItem task);
        void Delete(Guid id);
        void Save();
        void Load();
    }
}