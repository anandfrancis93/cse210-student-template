using System;

public class Assignment : SchoolTask
{
    private int _points;

    public Assignment(string title, DateTime dueDate, int points)
        : base(title, dueDate)
    {
        _points = points;
    }

    public override string GetDetails()
    {
        return $"Assignment: {GetBaseDetails()} - {_points} points";
    }

    public override string GetSaveString()
    {
        return $"Assignment|{GetTitle()}|{GetDueDate():yyyy-MM-dd}|{IsComplete()}|{_points}";
    }
}