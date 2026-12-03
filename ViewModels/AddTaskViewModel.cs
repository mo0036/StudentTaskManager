using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentTaskManager.Models;
using StudentTaskManager.Services;
using System.Diagnostics;

namespace StudentTaskManager.ViewModels;

[QueryProperty(nameof(TaskId), "id")]
public partial class AddTaskViewModel : ObservableObject
{
    private readonly ITaskStore _store;

    private StudentTask? _editingTask;

    [ObservableProperty]
    private string taskId = "";

    [ObservableProperty]
    private string title = "";

    [ObservableProperty]
    private string description = "";

    [ObservableProperty]
    private string category = "Assignment";

    [ObservableProperty]
    private DateTime dueDate = DateTime.Today;

    [ObservableProperty]
    private string priority = "Medium";

    [ObservableProperty]
    private string pageTitle = "Add New Task";

    public AddTaskViewModel(ITaskStore store)
    {
        _store = store;

        Debug.WriteLine("EDIT: ViewModel created");
    }

    partial void OnTaskIdChanged(string value)
    {
        Debug.WriteLine($"EDIT: Received ID = {value}");

        if (int.TryParse(value, out int id))
        {
            _editingTask = _store.GetTasks()
                .FirstOrDefault(t => t.Id == id);

            if (_editingTask != null)
            {
                Debug.WriteLine("EDIT: Task found");

                Title = _editingTask.Title;
                Description = _editingTask.Description;
                Category = _editingTask.Category;
                DueDate = _editingTask.DueDate;
                Priority = _editingTask.Priority;
                PageTitle = "Edit Task";

                Debug.WriteLine("EDIT: Data loaded successfully");
            }
        }
    }

    [RelayCommand]
    private async Task Save()
    {
        if (string.IsNullOrWhiteSpace(Title))
            return;

        if (_editingTask != null)
        {
            _editingTask.Title = Title;
            _editingTask.Description = Description;
            _editingTask.Category = Category;
            _editingTask.DueDate = DueDate;
            _editingTask.Priority = Priority;

            await Shell.Current.GoToAsync("../..");
        }
        else
        {
            var task = new StudentTask
            {
                Id = _store.GetTasks().Count == 0
                    ? 1
                    : _store.GetTasks().Max(t => t.Id) + 1,

                Title = Title,
                Description = Description,
                Category = Category,
                DueDate = DueDate,
                Priority = Priority,
                IsCompleted = false
            };

            _store.AddTask(task);

            await Shell.Current.GoToAsync("..");
        }
    }
}