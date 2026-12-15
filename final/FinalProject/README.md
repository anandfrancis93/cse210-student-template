# Study Planner

Study Planner is a C# console program for organizing school tasks by course. It supports assignments, exams, and readings, and shows incomplete tasks in due-date order.

## Run

The project targets .NET 10. With the .NET 10 SDK installed, open a terminal in `final/FinalProject` and run `dotnet run`.

## Use

Use the menu to add a course, add a task, show upcoming tasks, mark a task complete, or save and quit. Enter a valid date when prompted. Text entries cannot contain the `|` character.

## Saving

The program loads `planner.txt` at startup and saves to it when Save and quit is selected. The file is in the current working directory.

## Design

`Program` creates the planner, file manager, and menu. `Menu` handles the console interaction. `Planner` manages courses and orders upcoming tasks; `Course` holds a course's tasks. `FileManager` saves and loads the data. `InputReader` validates text, numbers, and dates.

`SchoolTask` is an abstract base class for common task information. `Assignment`, `Exam`, and `Reading` inherit from it and override methods for their details and saved form.