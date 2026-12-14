using System;

public class Menu
{
    private Planner _planner;
    private FileManager _fileManager;

    public Menu(Planner planner, FileManager fileManager)
    {
        _planner = planner;
        _fileManager = fileManager;
    }

    public void Run()
    {
        _planner.SetCourses(_fileManager.Load());

        string choice = "";
        while (choice != "5")
        {
            DisplayOptions();
            Console.Write("Select a choice from the menu: ");
            choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddCourse();
                    break;
                case "2":
                    AddTask();
                    break;
                case "3":
                    ShowUpcomingTasks();
                    break;
                case "4":
                    MarkTaskComplete();
                    break;
                case "5":
                    _fileManager.Save(_planner.GetCourses());
                    Console.WriteLine("Goodbye!");
                    break;
                default:
                    Console.WriteLine("Please enter a number from 1 to 5.");
                    break;
            }
            Console.WriteLine();
        }
    }

    private void DisplayOptions()
    {
        Console.WriteLine("=== Study Planner ===");
        Console.WriteLine("  1. Add a course");
        Console.WriteLine("  2. Add a task");
        Console.WriteLine("  3. Show upcoming tasks");
        Console.WriteLine("  4. Mark a task complete");
        Console.WriteLine("  5. Save and quit");
    }

    private void AddCourse()
    {
        Console.Write("Course name: ");
        string name = Console.ReadLine();

        if (_planner.FindCourse(name) != null)
        {
            Console.WriteLine("That course already exists.");
            return;
        }

        _planner.AddCourse(new Course(name));
        Console.WriteLine($"Added {name}.");
    }

    private void AddTask()
    {
        Course course = ChooseCourse();
        if (course == null)
        {
            return;
        }

        Console.WriteLine("Task types: 1. Assignment  2. Exam  3. Reading");
        Console.Write("Which type? ");
        string type = Console.ReadLine();

        SchoolTask task = CreateTask(type);
        if (task == null)
        {
            Console.WriteLine("That is not a valid task type.");
            return;
        }

        course.AddTask(task);
        Console.WriteLine($"Added to {course.GetName()}: {task.GetDetails()}");
    }

    private SchoolTask CreateTask(string type)
    {
        if (type != "1" && type != "2" && type != "3")
        {
            return null;
        }

        Console.Write("Title: ");
        string title = Console.ReadLine();
        DateTime dueDate = ReadDate("Due date (MM/DD/YYYY): ");

        if (type == "1")
        {
            int points = ReadNumber("Points: ");
            return new Assignment(title, dueDate, points);
        }
        if (type == "2")
        {
            Console.Write("Location: ");
            string location = Console.ReadLine();
            return new Exam(title, dueDate, location);
        }

        int pages = ReadNumber("Number of pages: ");
        return new Reading(title, dueDate, pages);
    }

    private void ShowUpcomingTasks()
    {
        List<SchoolTask> upcoming = _planner.GetUpcomingTasks();
        if (upcoming.Count == 0)
        {
            Console.WriteLine("No upcoming tasks. Nice work!");
            return;
        }

        Console.WriteLine("Upcoming tasks:");
        foreach (SchoolTask task in upcoming)
        {
            // Polymorphism: each task type shows its own details.
            Console.WriteLine($"  {task.GetDetails()}");
        }
    }

    private void MarkTaskComplete()
    {
        Course course = ChooseCourse();
        if (course == null)
        {
            return;
        }

        List<SchoolTask> tasks = course.GetIncompleteTasks();
        if (tasks.Count == 0)
        {
            Console.WriteLine("This course has no incomplete tasks.");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {tasks[i].GetDetails()}");
        }

        int number = ReadNumber("Which task is complete? ");
        if (number < 1 || number > tasks.Count)
        {
            Console.WriteLine("That is not a valid task number.");
            return;
        }

        tasks[number - 1].MarkComplete();
        Console.WriteLine($"Marked complete: {tasks[number - 1].GetTitle()}");
    }

    // Helper: lists the courses and returns the one the user picks.
    private Course ChooseCourse()
    {
        List<Course> courses = _planner.GetCourses();
        if (courses.Count == 0)
        {
            Console.WriteLine("Add a course first.");
            return null;
        }

        Console.WriteLine("Courses:");
        foreach (Course c in courses)
        {
            Console.WriteLine($"  - {c.GetName()}");
        }
        Console.Write("Course name: ");
        Course course = _planner.FindCourse(Console.ReadLine());

        if (course == null)
        {
            Console.WriteLine("Course not found.");
        }
        return course;
    }

    // Helper: asks until the user types a whole number.
    private int ReadNumber(string prompt)
    {
        int number;
        Console.Write(prompt);
        while (!int.TryParse(Console.ReadLine(), out number))
        {
            Console.Write("Please type a whole number: ");
        }
        return number;
    }

    // Helper: asks until the user types a valid date.
    private DateTime ReadDate(string prompt)
    {
        DateTime date;
        Console.Write(prompt);
        while (!DateTime.TryParse(Console.ReadLine(), out date))
        {
            Console.Write("Please type a date like 12/18/2026: ");
        }
        return date;
    }
}