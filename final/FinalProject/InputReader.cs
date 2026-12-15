public class InputReader
{
// Helper: asks until the user types some text without a "|".
    // The "|" character is used to separate fields in the save file.
    public string ReadText(string prompt)
    {
        Console.Write(prompt);
        string text = Console.ReadLine().Trim();
        while (text == "" || text.Contains("|"))
        {
            Console.Write("Please type some text without the | character: ");
            text = Console.ReadLine().Trim();
        }
        return text;
    }

    // Helper: asks until the user types a whole number.
    public int ReadNumber(string prompt)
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
    public DateTime ReadDate(string prompt)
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