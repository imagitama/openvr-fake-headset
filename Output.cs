public static class Output
{
    private static readonly StreamWriter _writer =
        new("log.txt", append: true) { AutoFlush = true };

    public static void Send(string message)
    {
        DateTime date = DateTime.Now;
        string messageWithDate = $"{date:HH:mm:ss} {message}";
        Console.WriteLine(messageWithDate);
        _writer.WriteLine(messageWithDate);
    }

    public static void Dispose() => _writer.Dispose();
}