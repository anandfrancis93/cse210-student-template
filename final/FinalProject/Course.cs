using System;

public class Course
{
    private string _name;
    private List<SchoolTask> _tasks;

    public Course(string name)
    {
        _name = name;
        _tasks = new List<SchoolTask>();
    }

    public string GetName()
    {
        return _name;
    }

    public void AddTask(SchoolTask task)
    {
        _tasks.Add(task);
    }

    public List<SchoolTask> GetTasks()
    {
        List<SchoolTask> tasks = new List<SchoolTask>();
        foreach (SchoolTask task in _tasks)
        {
            tasks.Add(task);
        }
        return tasks;
    }

    public List<SchoolTask> GetIncompleteTasks()
    {
        List<SchoolTask> incomplete = new List<SchoolTask>();
        foreach (SchoolTask task in _tasks)
        {
            if (!task.IsComplete())
            {
                incomplete.Add(task);
            }
        }
        return incomplete;
    }
}