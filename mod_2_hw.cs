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
public void PrintPositiveNumbers(int[] numbers)
{
    for (int i = 0; i < numbers.Length; i++)
    {
        if (numbers[i] > 0)
        {
            Console.WriteLine(numbers[i]);
        }
    }
}

//5

public int Divide(int a, int b)

{
    if (b == 0)
    {
        return 0;
    }

    return a / b;

}
//6

public class User
{
    public string Name { get; set; }

    public string Email { get; set; }

    public string Address { get; set; }

    public class UserManager
    {

        public void SaveToDatabase(User user)
        {

            // Код для сохранения пользователя в базу данных

        }
    }
    public class MessageService
    {
        public void SendEmail()
        {
            // Код для отправки электронного письма пользователю

        }
    }
    public class LabelPrinter
    {
        public void PrintAddressLabel()
        {
            // Код для печати адресного ярлыка

        }
    }

}
//7


public class FileReader
{
    public string ReadFile(string filePath)
    {


        return File.ReadAllText(filePath);
    }
}

//8 

public interface IReportFormat
{
    void Generate(string reportData);
}

// PDF реализация
public class PdfReport : IReportFormat
{
    public void Generate(string reportData)
    {

        Console.WriteLine("PDF report generated: " + reportData);
    }
}

public class ReportGenerator
{
    private readonly IReportFormat _reportFormat;

    public ReportGenerator(IReportFormat reportFormat)
    {
        _reportFormat = reportFormat;
    }

    public void GenerateReport(string reportData)
    {
        _reportFormat.Generate(reportData);
    }
}
