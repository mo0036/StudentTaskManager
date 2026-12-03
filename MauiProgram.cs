using StudentTaskManager.Views;
using StudentTaskManager.ViewModels;
using StudentTaskManager.Services;
using Microsoft.Extensions.Logging;

namespace StudentTaskManager
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif
            builder.Services.AddSingleton<ITaskStore, MockTaskStore>();
            builder.Services.AddTransient<DashboardViewModel>();
            builder.Services.AddTransient<DashboardPage>();
            builder.Services.AddTransient<TaskListViewModel>();
            builder.Services.AddTransient<TaskListPage>();
            builder.Services.AddTransient<AddTaskViewModel>();
            builder.Services.AddTransient<AddTaskPage>();
            builder.Services.AddTransient<TaskDetailsViewModel>();
            builder.Services.AddTransient<TaskDetailsPage>();
            return builder.Build();
        }
    }
}
