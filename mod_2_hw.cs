//1
using System;

public class Logger
{
    public void LogError(string message)

    {
        Log("ERROR", message);
    }
    public void LogWarning(string message)
    {
        Log("WARNING", message);

    }
    public void LogInfo(string message)
    {
        Log("INFO", message);
    }
    public void Log(string type, string message)
    {
        Console.WriteLine(type + ": " + message);
    }
}

//2



public static class DatabaseConfig
{
    public static string ConnectionString { get; } = "Server=myServer;Database=myDB;User Id=myUser;Password=myPass;";
}
public class DatabaseService

{
    public void Connect()
    {
        var connection = DatabaseConfig.ConnectionString;
        // Логика подключения к базе данных
    }
}
public class LoggingService
{
    public void Log(string message)
    {
        var connection = DatabaseConfig.ConnectionString;
        // Логика записи лога в базу данных

    }
}

//3

public void ProcessNumbers(int[] numbers)
{

    if (numbers == null) return;

    foreach (var number in numbers)
    {

        if (number > 0)
        {
            Console.WriteLine(number);
        }
    }
}

//4
Избегание ненужного использования LINQ

public void PrintPositiveNumbers(int[] numbers)

{

    var positiveNumbers = numbers.Where(n => n > 0).OrderBy(n => n).ToList();


    foreach (var number in positiveNumbers)

    {

        Console.WriteLine(number);

    }

}