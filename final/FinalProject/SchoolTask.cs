using System;

// Base class for every school task.
// Each derived class must override GetDetails() and GetSaveString().
public abstract class SchoolTask
{
    private string _title;
    private DateTime _dueDate;
    private bool _isComplete;

    public SchoolTask(string title, DateTime dueDate)
    {
        _title = title;
        _dueDate = dueDate;
        _isComplete = false;
    }

    public string GetTitle()
    {
        return _title;
    }

    public DateTime GetDueDate()
    {
        return _dueDate;
    }

    public bool IsComplete()
    {
        return _isComplete;
    }

    public void MarkComplete()
    {
        _isComplete = true;
    }

    // Shared text that every derived class can reuse in GetDetails().
    protected string GetBaseDetails()
    {
        string box = "[ ]";
        if (_isComplete)
        {
            box = "[X]";
        }
        return $"{box} {_title} (due {_dueDate:MMM d, yyyy})";
    }

    public abstract string GetDetails();

    public abstract string GetSaveString();
}