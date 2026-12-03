using CommunityToolkit.Mvvm.ComponentModel;

namespace StudentTaskManager.Models;

public partial class StudentTask : ObservableObject
{
    public int Id { get; set; }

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
    private bool isCompleted;
}