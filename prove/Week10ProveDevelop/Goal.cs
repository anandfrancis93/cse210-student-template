using System;

// Base class for every kind of goal.
// It holds everything the goals share: name, description and points.
public abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    public Goal(string shortName, string description, int points)
    {
        _shortName = shortName;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public string GetDescription()
    {
        return _description;
    }

    public int GetPoints()
    {
        return _points;
    }

    // Each goal type decides how many points it gives when recorded.
    public abstract int RecordEvent();

    // Each goal type decides when it counts as complete.
    public abstract bool IsComplete();

    // Each goal type saves itself as one line of text.
    public abstract string GetStringRepresentation();

    // Shared display format. ChecklistGoal overrides this to add its progress.
    public virtual string GetDetailsString()
    {
        string checkBox = "[ ]";
        if (IsComplete())
        {
            checkBox = "[X]";
        }

        return $"{checkBox} {_shortName} ({_description})";
    }
}