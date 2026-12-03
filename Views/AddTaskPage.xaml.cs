using StudentTaskManager.ViewModels;

namespace StudentTaskManager.Views;

public partial class AddTaskPage : ContentPage
{
    public AddTaskPage(AddTaskViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}