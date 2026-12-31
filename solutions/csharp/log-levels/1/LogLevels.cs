using System;

static class LogLine
{
    public static string Message(string logLine)
    {
        return logLine.Split(":")[1].Trim();
    }

    public static string LogLevel(string logLine)
    {
        return logLine.Split(":")[0].ToLower().Replace(']', ' ').Replace('[',' ').Trim();
    }

    public static string Reformat(string logLine)
    {
        var tokens = logLine.Split(":");

        var type = tokens[0].ToLower().Replace(']', ')').Replace('[', '(');

        var message = tokens[1].Trim();

        return message + " " + type;
    }
}
