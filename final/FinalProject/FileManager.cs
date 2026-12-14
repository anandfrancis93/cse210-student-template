using System;

public class FileManager
{
    private string _fileName;

    public FileManager(string fileName)
    {
        _fileName = fileName;
    }

    // TODO (final project): write each course and each task's
    // GetSaveString() to _fileName.
    public void Save(List<Course> courses)
    {
        Console.WriteLine($"Saving to {_fileName} is not built yet.");
    }

    // TODO (final project): read _fileName and rebuild the courses.
    public List<Course> Load()
    {
        return new List<Course>();
    }

    // TODO (final project): turn one saved line back into an
    // Assignment, Exam or Reading object.
    private SchoolTask CreateTaskFromLine(string line)
    {
        return null;
    }
}