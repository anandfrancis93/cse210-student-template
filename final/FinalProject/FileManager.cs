using System;
using System.IO;

public class FileManager
{
    private string _fileName;

    public FileManager(string fileName)
    {
        _fileName = fileName;
    }

    // Writes one line for each course, followed by one line for each of its tasks.
    public void Save(List<Course> courses)
    {
        using (StreamWriter outputFile = new StreamWriter(_fileName))
        {
            foreach (Course course in courses)
            {
                outputFile.WriteLine($"Course|{course.GetName()}");
                foreach (SchoolTask task in course.GetTasks())
                {
                    outputFile.WriteLine(task.GetSaveString());
                }
            }
        }
        Console.WriteLine($"Saved to {_fileName}.");
    }

    // Reads the file and rebuilds the courses and their tasks.
    public List<Course> Load()
    {
        List<Course> courses = new List<Course>();
        if (!File.Exists(_fileName))
        {
            return courses;
        }

        string[] lines = File.ReadAllLines(_fileName);
        Course currentCourse = null;

        foreach (string line in lines)
        {
            string[] parts = line.Split("|");
            if (parts[0] == "Course")
            {
                currentCourse = new Course(parts[1]);
                courses.Add(currentCourse);
            }
            else if (currentCourse != null)
            {
                SchoolTask task = CreateTaskFromLine(line);
                if (task != null)
                {
                    currentCourse.AddTask(task);
                }
            }
        }
        return courses;
    }

    // Turns one saved line back into an Assignment, Exam or Reading.
    // Line format: Type|Title|DueDate|IsComplete|Extra
    private SchoolTask CreateTaskFromLine(string line)
    {
        string[] parts = line.Split("|");
        if (parts.Length != 5)
        {
            return null;
        }

        string type = parts[0];
        string title = parts[1];
        DateTime dueDate = DateTime.Parse(parts[2]);
        bool isComplete = bool.Parse(parts[3]);

        SchoolTask task = null;
        if (type == "Assignment")
        {
            task = new Assignment(title, dueDate, int.Parse(parts[4]));
        }
        else if (type == "Exam")
        {
            task = new Exam(title, dueDate, parts[4]);
        }
        else if (type == "Reading")
        {
            task = new Reading(title, dueDate, int.Parse(parts[4]));
        }

        if (task != null && isComplete)
        {
            task.MarkComplete();
        }
        return task;
    }
}