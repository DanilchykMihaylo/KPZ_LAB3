using System.Text.RegularExpressions;

interface ISmartTextReader
{
    char[][] ReadFile(string path);
}

class SmartTextReader : ISmartTextReader
{
    public char[][] ReadFile(string path)
    {
        string[] lines = File.ReadAllLines(path);

        char[][] result = new char[lines.Length][];

        for (int i = 0; i < lines.Length; i++)
        {
            result[i] = lines[i].ToCharArray();
        }

        return result;
    }
}

class SmartTextChecker : ISmartTextReader
{
    private SmartTextReader reader;

    public SmartTextChecker()
    {
        reader = new SmartTextReader();
    }

    public char[][] ReadFile(string path)
    {
        Console.WriteLine($"Opening file: {path}");

        char[][] text = reader.ReadFile(path);

        Console.WriteLine("File successfully read");

        int linesCount = text.Length;
        int charsCount = 0;

        foreach (char[] line in text)
        {
            charsCount += line.Length;
        }

        Console.WriteLine($"Lines: {linesCount}");
        Console.WriteLine($"Characters: {charsCount}");

        Console.WriteLine($"Closing file: {path}");

        return text;
    }
}

class SmartTextReaderLocker : ISmartTextReader
{
    private SmartTextReader reader;
    private Regex regex;

    public SmartTextReaderLocker(string pattern)
    {
        reader = new SmartTextReader();
        regex = new Regex(pattern);
    }

    public char[][] ReadFile(string path)
    {
        if (regex.IsMatch(path))
        {
            Console.WriteLine("Access denied!");
            return null;
        }

        return reader.ReadFile(path);
    }
}

class Proxy
{
    static void Main()
    {
        File.WriteAllText("test.txt",
@"Hello World
Proxy Pattern
C# Programming");

        Console.WriteLine("=== SmartTextChecker ===");

        ISmartTextReader checker = new SmartTextChecker();
        char[][] text1 = checker.ReadFile("test.txt");

        Console.WriteLine();

        Console.WriteLine("=== SmartTextReaderLocker ===");

        ISmartTextReader locker =
            new SmartTextReaderLocker(@".*\.txt");

        char[][] text2 = locker.ReadFile("test.txt");
    }
}