using System;

public class Reading : SchoolTask
{
    private int _pageCount;

    public Reading(string title, DateTime dueDate, int pageCount)
        : base(title, dueDate)
    {
        _pageCount = pageCount;
    }

    public override string GetDetails()
    {
        return $"Reading: {GetBaseDetails()} - {_pageCount} pages";
    }

    public override string GetSaveString()
    {
        return $"Reading|{GetTitle()}|{GetDueDate():yyyy-MM-dd}|{IsComplete()}|{_pageCount}";
    }
}