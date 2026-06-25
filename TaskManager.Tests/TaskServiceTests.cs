using System;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TaskManager.Core.Services;
// ВАЖНО! Используем полное имя
using TaskManager.Core.Enums;

namespace TaskManager.Tests
{
    [TestClass]
    public class TaskServiceTests
    {
        private TaskService _service;
        private TestTaskRepository _repository;

        [TestInitialize]
        public void Setup()
        {
            _repository = new TestTaskRepository();
            _service = new TaskService(_repository);
        }

        [TestMethod]
        public void AddTask_ShouldIncreaseTaskCount()
        {
            var initialCount = _service.GetAllTasks().Count();
            _service.AddTask("Тестовая задача", "Описание", 2, DateTime.Now.AddDays(5));
            Assert.AreEqual(initialCount + 1, _service.GetAllTasks().Count());
        }

        [TestMethod]
        public void GetTasksByStatus_ShouldReturnOnlyTasksWithSpecifiedStatus()
        {
            _service.AddTask("Задача 1", "", 1, DateTime.Now);
            _service.AddTask("Задача 2", "", 1, DateTime.Now);

            var allTasks = _service.GetAllTasks();
            var firstTask = allTasks.First();

            _service.UpdateTask(
                firstTask.Id,
                firstTask.Title,
                firstTask.Description,
                firstTask.Priority,
                firstTask.DueDate,
                TaskManager.Core.Enums.TaskStatus.Completed,
                firstTask.IsImportant
            );

            var completedTasks = _service.GetTasksByStatus(TaskManager.Core.Enums.TaskStatus.Completed);
            Assert.AreEqual(1, completedTasks.Count());
        }

        [TestMethod]
        public void SearchTasks_ShouldReturnMatchingTasks()
        {
            _service.AddTask("Купить продукты", "Молоко, хлеб", 2, DateTime.Now);
            _service.AddTask("Позвонить маме", "Важный звонок", 1, DateTime.Now);

            var searchResult = _service.SearchTasks("продукты");
            Assert.AreEqual(1, searchResult.Count());
            Assert.AreEqual("Купить продукты", searchResult.First().Title);
        }

        [TestMethod]
        public void DeleteTask_ShouldRemoveTask()
        {
            _service.AddTask("Задача для удаления", "", 1, DateTime.Now);
            var task = _service.GetAllTasks().First();

            _service.DeleteTask(task.Id);
            Assert.AreEqual(0, _service.GetAllTasks().Count());
        }

        [TestMethod]
        public void UpdateTask_ShouldModifyTask()
        {
            _service.AddTask("Старое название", "Старое описание", 1, DateTime.Now);
            var task = _service.GetAllTasks().First();

            _service.UpdateTask(
                task.Id,
                "Новое название",
                "Новое описание",
                3,
                DateTime.Now.AddDays(10),
                TaskManager.Core.Enums.TaskStatus.InProgress,
                true
            );

            var updatedTask = _service.GetAllTasks().First();
            Assert.AreEqual("Новое название", updatedTask.Title);
            Assert.AreEqual(3, updatedTask.Priority);
            Assert.AreEqual(TaskManager.Core.Enums.TaskStatus.InProgress, updatedTask.Status);
            Assert.IsTrue(updatedTask.IsImportant);
        }

        [TestMethod]
        public void GetStatistics_ShouldReturnCorrectCounts()
        {
            _service.AddTask("Задача 1", "", 1, DateTime.Now.AddDays(-1));
            _service.AddTask("Задача 2", "", 1, DateTime.Now.AddDays(5), true);

            var tasks = _service.GetAllTasks();
            var firstTask = tasks.First();

            _service.UpdateTask(
                firstTask.Id,
                firstTask.Title,
                firstTask.Description,
                firstTask.Priority,
                firstTask.DueDate,
                TaskManager.Core.Enums.TaskStatus.Completed,
                firstTask.IsImportant
            );

            var stats = _service.GetStatistics();
            Assert.AreEqual(2, stats.TotalTasks);
            Assert.AreEqual(1, stats.CompletedTasks);
            Assert.AreEqual(1, stats.OverdueTasks);
            Assert.AreEqual(1, stats.ImportantTasks);
        }

        [TestMethod]
        public void AddTask_WithEmptyTitle_ShouldThrowException()
        {
            try
            {
                _service.AddTask("", "Описание", 1, DateTime.Now);
                Assert.Fail("Ожидалось исключение, но его не было");
            }
            catch (ArgumentException)
            {
                // Ожидаемое исключение - тест пройден
            }
        }

        [TestMethod]
        public void AddTask_WithPastDate_ShouldThrowException()
        {
            try
            {
                _service.AddTask("Задача", "Описание", 1, DateTime.Now.AddDays(-1));
                Assert.Fail("Ожидалось исключение, но его не было");
            }
            catch (ArgumentException)
            {
                // Ожидаемое исключение - тест пройден
            }
        }
    }
}