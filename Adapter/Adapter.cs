using System;
using System.IO;

class Logger
{
    public virtual void Log(string message)
    {
        ConsoleColor originalForeground = Console.ForegroundColor;

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"LOG: {message}");

        Console.ForegroundColor = originalForeground;
    }

    public virtual void Error(string message)
    {
        ConsoleColor originalForeground = Console.ForegroundColor;

        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"ERROR: {message}");

        Console.ForegroundColor = originalForeground;
    }

    public virtual void Warn(string message)
    {
        ConsoleColor originalForeground = Console.ForegroundColor;

        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine($"WARNING: {message}");

        Console.ForegroundColor = originalForeground;
    }
}

class FileWriter
{
    private string path;

    public FileWriter(string path)
    {
        this.path = path;
    }

    public void Write(string text)
    {
        File.AppendAllText(path, text);
    }

    public void WriteLine(string text)
    {
        File.AppendAllText(path, text + "\n");
    }
}

class FileLoggerAdapter : Logger
{
    private FileWriter fileWriter;

    public FileLoggerAdapter(FileWriter fileWriter)
    {
        this.fileWriter = fileWriter;
    }

    public override void Log(string message)
    {
        fileWriter.WriteLine($"LOG: {message}");
    }

    public override void Error(string message)
    {
        fileWriter.WriteLine($"ERROR: {message}");
    }

    public override void Warn(string message)
    {
        fileWriter.WriteLine($"WARNING: {message}");
    }
}

class Adapter
{
    static void Main()
    {
        Logger logger = new Logger();

        logger.Log("Програма запущена");
        logger.Warn("Низький рiвень пам'ятi");
        logger.Error("Сталася помилка");

        Console.WriteLine();

        FileWriter writer = new FileWriter("log.txt");
        Logger fileLogger = new FileLoggerAdapter(writer);

        fileLogger.Log("Запис у файл");
        fileLogger.Warn("Попередження у файлі");
        fileLogger.Error("Помилка у файлі");

        Console.WriteLine("Повiдомлення записанi у файл log.txt");
    }
}