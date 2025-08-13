using System.Text.Json;

public static class LogExtensions
{
    public static void LogAsJs<T>(this IEnumerable<T> list, string title = "")
    {
        Console.WriteLine(title + JsonSerializer.Serialize(list, new JsonSerializerOptions
        {
          WriteIndented = true
        }));
    }
}
