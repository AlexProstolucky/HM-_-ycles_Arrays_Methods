namespace Methods;

public static class MethodsTasks
{
    public static bool IsEven(int number) => number % 2 == 0;

    public static int Max(int a, int b) => a > b ? a : b;

    public static int Max(int a, int b, int c) => Max(Max(a, b), c);

    public static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;
        for (int i = 3; i * i <= n; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    public static string ReverseString(string str)
    {
        if (string.IsNullOrEmpty(str)) return str;
        char[] arr = str.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public static int CountVowels(string str)
    {
        if (string.IsNullOrEmpty(str)) return 0;
        string vowels = "аеєиіїоуюя";
        int count = 0;
        foreach (char c in str.ToLower())
            if (vowels.Contains(c)) count++;
        return count;
    }

    public static int CountWords(string sentence)
    {
        if (string.IsNullOrWhiteSpace(sentence)) return 0;
        return sentence.Trim().Split(new[] { ' ', '\t', '\n' }, StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static bool IsPalindrome(string str)
    {
        if (string.IsNullOrEmpty(str)) return true;

        string cleaned = new string(str
            .Where(char.IsLetterOrDigit)
            .Select(char.ToLowerInvariant)
            .ToArray());

        return cleaned.SequenceEqual(cleaned.Reverse());
    }

    public static double Power(double baseNum, int exponent)
    {
        if (exponent == 0) return 1;
        if (exponent < 0)
            return 1 / Power(baseNum, -exponent);

        double result = 1;
        for (int i = 0; i < exponent; i++)
            result *= baseNum;
        return result;
    }

    public static bool IsLeapYear(int year)
    {
        return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
    }
}