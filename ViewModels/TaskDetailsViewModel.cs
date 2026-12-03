using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentTaskManager.Models;
using StudentTaskManager.Services;

namespace StudentTaskManager.ViewModels;

[QueryProperty(nameof(TaskId), "id")]
public partial class TaskDetailsViewModel : ObservableObject
{
    [RelayCommand]
    private async Task Edit()
    {
        if (SelectedTask == null)
            return;

        await Shell.Current.GoToAsync(
            $"edittask?id={SelectedTask.Id}");
    }
    private readonly ITaskStore _store;

    [ObservableProperty]
    private string taskId = "";

    [ObservableProperty]
    private StudentTask? selectedTask;

    public TaskDetailsViewModel(ITaskStore store)
    {
        _store = store;
    }

    partial void OnTaskIdChanged(string value)
    {
        if (int.TryParse(value, out int id))
        {
            SelectedTask = _store.GetTasks()
                .FirstOrDefault(t => t.Id == id);
        }
    }

    [RelayCommand]
    private async Task Complete()
    {
        if (SelectedTask == null)
            return;

        SelectedTask.IsCompleted = true;

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task Delete()
    {
        if (SelectedTask == null)
            return;

        _store.DeleteTask(SelectedTask);

        await Shell.Current.GoToAsync("..");
    }
}