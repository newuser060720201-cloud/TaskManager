using System;
using System.Windows;
using System.Windows.Controls;
using TaskManager.Core.Models;

namespace TaskManager.WPF
{
    public partial class TaskEditDialog : Window
    {
        public TaskItem TaskData { get; private set; }

        public TaskEditDialog(TaskItem task = null)
        {
            InitializeComponent();
            dpDueDate.SelectedDate = DateTime.Now.AddDays(7);

            if (task != null)
            {
                txtTitle.Text = task.Title;
                txtDescription.Text = task.Description;

                foreach (ComboBoxItem item in cmbPriority.Items)
                {
                    if (item.Tag?.ToString() == task.Priority.ToString())
                    {
                        cmbPriority.SelectedItem = item;
                        break;
                    }
                }

                dpDueDate.SelectedDate = task.DueDate;
                chkImportant.IsChecked = task.IsImportant;
                Title = "✏️ Редактирование задачи";
            }
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Введите название", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!dpDueDate.SelectedDate.HasValue)
            {
                MessageBox.Show("Выберите дату", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var priorityTag = (cmbPriority.SelectedItem as ComboBoxItem)?.Tag?.ToString();
            int priority = int.TryParse(priorityTag, out int p) ? p : 2;

            TaskData = new TaskItem
            {
                Title = txtTitle.Text.Trim(),
                Description = txtDescription.Text.Trim(),
                Priority = priority,
                DueDate = dpDueDate.SelectedDate.Value,
                IsImportant = chkImportant.IsChecked == true
            };

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}