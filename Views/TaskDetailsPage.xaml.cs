using StudentTaskManager.ViewModels;

namespace StudentTaskManager.Views;

public partial class TaskDetailsPage : ContentPage
{
    public TaskDetailsPage(TaskDetailsViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}