using CommunityToolkit.Mvvm.ComponentModel;
using StudentTaskManager.Models;
using StudentTaskManager.Services;
using System.Collections.ObjectModel;

namespace StudentTaskManager.ViewModels;

public partial class DashboardViewModel : ObservableObject
{
    private readonly ITaskStore _store;

    [ObservableProperty]
    private int totalTasks;

    [ObservableProperty]
    private int completedTasks;

    [ObservableProperty]
    private int pendingTasks;

    public ObservableCollection<StudentTask> UpcomingTasks { get; }
        = new();

    public DashboardViewModel(ITaskStore store)
    {
        _store = store;
        LoadTasks();
    }

    public void LoadTasks()
    {
        var tasks = _store.GetTasks();

        TotalTasks = tasks.Count;
        CompletedTasks = tasks.Count(t => t.IsCompleted);
        PendingTasks = TotalTasks - CompletedTasks;

        UpcomingTasks.Clear();

        foreach (var task in tasks
            .Where(t => !t.IsCompleted
                && t.DueDate.Date >= DateTime.Today)
            .OrderBy(t => t.DueDate))
        {
            UpcomingTasks.Add(task);
        }
    }
}