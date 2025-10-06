using System;

public class EnglishChecker
{
    public static bool ContainsEnglish(string input)
    {
        if (input == null) return false;
        return input.IndexOf("english", StringComparison.OrdinalIgnoreCase) >= 0;
    }
}