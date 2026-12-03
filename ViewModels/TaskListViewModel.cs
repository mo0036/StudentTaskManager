using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentTaskManager.Models;
using StudentTaskManager.Services;
using System.Collections.ObjectModel;

namespace StudentTaskManager.ViewModels;

public partial class TaskListViewModel : ObservableObject
{
    private readonly ITaskStore _store;

    [ObservableProperty]
    private string searchText = "";

    [ObservableProperty]
    private string selectedFilter = "All";

    [ObservableProperty]
    private string selectedPriority = "All";

    [ObservableProperty]
    private string selectedCategory = "All";

    public ObservableCollection<StudentTask> Tasks { get; }
        = new();

    public TaskListViewModel(ITaskStore store)
    {
        _store = store;
        LoadTasks();
    }

    partial void OnSearchTextChanged(string value)
    {
        LoadTasks();
    }

    partial void OnSelectedFilterChanged(string value)
    {
        LoadTasks();
    }

    partial void OnSelectedPriorityChanged(string value)
    {
        LoadTasks();
    }

    partial void OnSelectedCategoryChanged(string value)
    {
        LoadTasks();
    }

    public void LoadTasks()
    {
        Tasks.Clear();

        foreach (var task in _store.GetTasks())
        {
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                if (!task.Title.ToLower()
                    .Contains(SearchText.ToLower()))
                    continue;
            }

            if (SelectedFilter == "Completed"
                && !task.IsCompleted)
                continue;

            if (SelectedFilter == "Pending"
                && task.IsCompleted)
                continue;

            if (SelectedPriority != "All"
                && task.Priority != SelectedPriority)
                continue;

            if (SelectedCategory != "All"
                && task.Category != SelectedCategory)
                continue;

            Tasks.Add(task);
        }
    }

    [RelayCommand]
    private async Task OpenTask(StudentTask task)
    {
        if (task == null)
            return;

        await Shell.Current.GoToAsync(
            $"taskdetails?id={task.Id}");
    }

    [RelayCommand]
    private async Task AddTask()
    {
        await Shell.Current.GoToAsync("addtask");
    }
}