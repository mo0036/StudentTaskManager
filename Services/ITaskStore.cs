using StudentTaskManager.Models;

namespace StudentTaskManager.Services;

public interface ITaskStore
{
    List<StudentTask> GetTasks();
    void AddTask(StudentTask task);
    void DeleteTask(StudentTask task);
}