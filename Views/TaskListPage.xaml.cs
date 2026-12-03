using StudentTaskManager.ViewModels;
using StudentTaskManager.Models;

namespace StudentTaskManager.Views;

public partial class TaskListPage : ContentPage
{
    private readonly TaskListViewModel _vm;

    public TaskListPage(TaskListViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadTasks();
    }

    private async void OnTaskSelected(
        object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is StudentTask task)
        {
            ((CollectionView)sender).SelectedItem = null;

            await _vm.OpenTaskCommand.ExecuteAsync(task);
        }
    }
}