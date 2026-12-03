using StudentTaskManager.Models;

namespace StudentTaskManager.Services;

public class MockTaskStore : ITaskStore
{
    private List<StudentTask> _tasks = new()
    {
        new StudentTask
        {
            Id = 1,
            Title = "Software Quality",
            Description = "Complete the assignment",
            Category = "Assignment",
            DueDate = DateTime.Today.AddDays(2),
            Priority = "High",
            IsCompleted = false
        },

        new StudentTask
        {
            Id = 2,
            Title = "Algorithms",
            Description = "Study sorting algorithms",
            Category = "Exam",
            DueDate = DateTime.Today.AddDays(4),
            Priority = "Medium",
            IsCompleted = false
        },

        new StudentTask
        {
            Id = 3,
            Title = "Lab 7",
            Description = "Complete concurrency lab",
            Category = "Other",
            DueDate = DateTime.Today,
            Priority = "Low",
            IsCompleted = true
        }
    };

    public List<StudentTask> GetTasks()
    {
        return _tasks;
    }

    public void AddTask(StudentTask task)
    {
        _tasks.Add(task);
    }

    public void DeleteTask(StudentTask task)
    {
        _tasks.Remove(task);
    }
}