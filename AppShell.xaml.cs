using StudentTaskManager.Views;

namespace StudentTaskManager;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("addtask", typeof(AddTaskPage));
        Routing.RegisterRoute("taskdetails", typeof(TaskDetailsPage));
        Routing.RegisterRoute("edittask", typeof(AddTaskPage));
    }
}