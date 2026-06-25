using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Globalization;
using System.IO;
using TaskManager.Core.Models;
using TaskManager.Core.Services;
using TaskManager.Core.Enums;

namespace TaskManager.WPF
{
    public partial class MainWindow : Window
    {
        private TaskService _taskService;
        private IEnumerable<TaskItem> _currentTasks;
        private bool _isInitialized = false;

        public MainWindow()
        {
            InitializeComponent();

            // ОТКЛЮЧАЕМ ОБРАБОТЧИКИ НА ВРЕМЯ ИНИЦИАЛИЗАЦИИ
            cmbFilterStatus.SelectionChanged -= cmbFilterStatus_SelectionChanged;
            txtSearch.TextChanged -= txtSearch_TextChanged;

            // ЗАГРУЖАЕМ ДАННЫЕ
            try
            {
                // Создаём сервис
                CreateService();

                // Если сервис создан - загружаем данные
                if (_taskService != null)
                {
                    LoadData();
                    UpdateStatistics();
                }
                else
                {
                    txtStats.Text = "Ошибка: сервис не создан";
                    dgTasks.ItemsSource = new List<TaskItem>();
                }
            }
            catch (Exception ex)
            {
                txtStats.Text = $"Ошибка: {ex.Message}";
                dgTasks.ItemsSource = new List<TaskItem>();
                MessageBox.Show($"Ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // ВКЛЮЧАЕМ ОБРАБОТЧИКИ ОБРАТНО
                cmbFilterStatus.SelectionChanged += cmbFilterStatus_SelectionChanged;
                txtSearch.TextChanged += txtSearch_TextChanged;
                _isInitialized = true;
            }
        }

        private void CreateService()
        {
            try
            {
                // Путь к папке с данными
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                string dataPath = Path.Combine(appPath, "Data");

                if (!Directory.Exists(dataPath))
                {
                    Directory.CreateDirectory(dataPath);
                }

                string filePath = Path.Combine(dataPath, "tasks.json");

                var repository = new TaskRepositoryJson(filePath);
                _taskService = new TaskService(repository);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка: {ex.Message}");
                _taskService = null;
            }
        }

        private void LoadData()
        {
            // ГЛАВНАЯ ПРОВЕРКА
            if (_taskService == null)
            {
                dgTasks.ItemsSource = new List<TaskItem>();
                txtStats.Text = "Сервис не инициализирован. Перезапустите приложение.";
                return;
            }

            try
            {
                var tasks = _taskService.GetAllTasks().ToList();

                // Фильтр
                if (cmbFilterStatus.SelectedItem is ComboBoxItem selectedFilter)
                {
                    var filterText = selectedFilter.Content.ToString();
                    if (filterText != "Все задачи")
                    {
                        TaskManager.Core.Enums.TaskStatus? status = null;

                        if (filterText == "📌 Новая")
                            status = TaskManager.Core.Enums.TaskStatus.New;
                        else if (filterText == "⚙️ В процессе")
                            status = TaskManager.Core.Enums.TaskStatus.InProgress;
                        else if (filterText == "✅ Завершена")
                            status = TaskManager.Core.Enums.TaskStatus.Completed;

                        if (status.HasValue)
                        {
                            tasks = _taskService.GetTasksByStatus(status.Value).ToList();
                        }
                    }
                }

                // Поиск
                if (!string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    tasks = _taskService.SearchTasks(txtSearch.Text).ToList();
                }

                _currentTasks = tasks;
                dgTasks.ItemsSource = _currentTasks;
            }
            catch (Exception ex)
            {
                dgTasks.ItemsSource = new List<TaskItem>();
                txtStats.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void UpdateStatistics()
        {
            if (_taskService == null)
            {
                txtStats.Text = "Статистика недоступна";
                return;
            }

            try
            {
                var stats = _taskService.GetStatistics();
                txtStats.Text = $"Всего: {stats.TotalTasks} | Завершено: {stats.CompletedTasks} ({stats.CompletionRate:F1}%) | " +
                               $"Просрочено: {stats.OverdueTasks} | Важных: {stats.ImportantTasks}";
            }
            catch (Exception ex)
            {
                txtStats.Text = $"Ошибка: {ex.Message}";
            }
        }

        // ============================================================
        //  ОБРАБОТЧИКИ СОБЫТИЙ
        // ============================================================

        private void cmbFilterStatus_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (_isInitialized) LoadData();
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (_isInitialized) LoadData();
        }

        // ============================================================
        //  ОБРАБОТЧИКИ КНОПОК
        // ============================================================

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (_taskService == null)
            {
                MessageBox.Show("Сервис не инициализирован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var dialog = new TaskEditDialog();
            if (dialog.ShowDialog() == true && dialog.TaskData != null)
            {
                try
                {
                    _taskService.AddTask(
                        dialog.TaskData.Title,
                        dialog.TaskData.Description,
                        dialog.TaskData.Priority,
                        dialog.TaskData.DueDate,
                        dialog.TaskData.IsImportant
                    );
                    LoadData();
                    UpdateStatistics();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (_taskService == null)
            {
                MessageBox.Show("Сервис не инициализирован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (dgTasks.SelectedItem is TaskItem selectedTask)
            {
                var dialog = new TaskEditDialog(selectedTask);
                if (dialog.ShowDialog() == true && dialog.TaskData != null)
                {
                    try
                    {
                        _taskService.UpdateTask(
                            selectedTask.Id,
                            dialog.TaskData.Title,
                            dialog.TaskData.Description,
                            dialog.TaskData.Priority,
                            dialog.TaskData.DueDate,
                            selectedTask.Status,
                            dialog.TaskData.IsImportant
                        );
                        LoadData();
                        UpdateStatistics();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (_taskService == null)
            {
                MessageBox.Show("Сервис не инициализирован", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (dgTasks.SelectedItem is TaskItem selectedTask)
            {
                var result = MessageBox.Show($"Удалить '{selectedTask.Title}'?",
                    "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        _taskService.DeleteTask(selectedTask.Id);
                        LoadData();
                        UpdateStatistics();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите задачу", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnSortPriority_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTasks != null)
            {
                dgTasks.ItemsSource = _currentTasks.OrderByDescending(t => t.Priority);
            }
        }

        private void btnSortDate_Click(object sender, RoutedEventArgs e)
        {
            if (_currentTasks != null)
            {
                dgTasks.ItemsSource = _currentTasks.OrderBy(t => t.DueDate);
            }
        }
    }

    // ============================================================
    //  КОНВЕРТЕРЫ
    // ============================================================

    public class BoolToStarConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is true) ? "⭐" : "";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class BoolToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is true) ? Visibility.Visible : Visibility.Hidden;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class PriorityToTextConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            int priority = (int)value;
            switch (priority)
            {
                case 1: return "Низкий 🟢";
                case 2: return "Средний 🟡";
                case 3: return "Высокий 🔴";
                default: return "Не указан";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}