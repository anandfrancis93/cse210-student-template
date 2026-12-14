using System;

public class Exam : SchoolTask
{
    private string _location;

    public Exam(string title, DateTime dueDate, string location)
        : base(title, dueDate)
    {
        _location = location;
    }

    public override string GetDetails()
    {
        return $"Exam: {GetBaseDetails()} - at {_location}";
    }

    public override string GetSaveString()
    {
        return $"Exam|{GetTitle()}|{GetDueDate():yyyy-MM-dd}|{IsComplete()}|{_location}";
    }
}