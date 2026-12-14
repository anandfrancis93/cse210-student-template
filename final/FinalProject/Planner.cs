using System;

public class Planner
{
    private List<Course> _courses;

    public Planner()
    {
        _courses = new List<Course>();
    }

    public void AddCourse(Course course)
    {
        _courses.Add(course);
    }

    // Returns null when no course has that name.
    public Course FindCourse(string name)
    {
        foreach (Course course in _courses)
        {
            if (course.GetName().ToLower() == name.ToLower())
            {
                return course;
            }
        }
        return null;
    }

    public List<Course> GetCourses()
    {
        return _courses;
    }

    public void SetCourses(List<Course> courses)
    {
        _courses = courses;
    }

    // All incomplete tasks from every course, sorted by due date.
    public List<SchoolTask> GetUpcomingTasks()
    {
        List<SchoolTask> upcoming = new List<SchoolTask>();
        foreach (Course course in _courses)
        {
            foreach (SchoolTask task in course.GetIncompleteTasks())
            {
                // Find the first task that is due later, and insert before it.
                int index = 0;
                while (index < upcoming.Count && upcoming[index].GetDueDate() <= task.GetDueDate())
                {
                    index++;
                }
                upcoming.Insert(index, task);
            }
        }
        return upcoming;
    }
}