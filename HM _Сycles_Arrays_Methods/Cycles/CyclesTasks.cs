namespace Cycles;

public static class CyclesTasks
{
    public static void PrintEvenNumbers1To20()
    {
        Console.Write("Парні числа від 1 до 20: ");
        for (int i = 2; i <= 20; i += 2)
            Console.Write(i + " ");
        Console.WriteLine();
    }

    public static int Sum1To100() => 100 * 101 / 2;

    public static void PrintMultiplicationTable(int number)
    {
        Console.WriteLine($"Таблиця множення на {number}:");
        for (int i = 1; i <= 10; i++)
            Console.WriteLine($"{number} × {i} = {number * i}");
    }

    public static long Factorial(int n)
    {
        if (n < 0) return 0;
        if (n <= 1) return 1;
        long result = 1;
        for (int i = 2; i <= n; i++)
            result *= i;
        return result;
    }

    public static int Sum1To50() => 50 * 51 / 2;

    public static string ToBinary(int number)
    {
        if (number == 0) return "0";
        string result = "";
        int temp = number < 0 ? -number : number; 
        while (temp > 0)
        {
            result = (temp % 2) + result;
            temp /= 2;
        }
        return number < 0 ? "-" + result : result;
    }

    public static (int sum, int count) FibonacciSumLessThan(int limit)
    {
        if (limit <= 1) return (0, 0);

        int a = 1, b = 1;
        int sum = 2, count = 2;

        while (true)
        {
            int next = a + b;
            if (next >= limit) break;
            sum += next;
            count++;
            a = b;
            b = next;
        }
        return (sum, count);
    }

    public static int GCD(int a, int b)
    {
        a = Math.Abs(a);
        b = Math.Abs(b);
        while (b != 0)
        {
            int temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    private static bool IsPrime(int n)
    {
        if (n < 2) return false;
        if (n == 2) return true;
        if (n % 2 == 0) return false;
        for (int i = 3; i * i <= n; i += 2)
            if (n % i == 0) return false;
        return true;
    }

    public static int SumOfPrimesUpTo50()
    {
        int sum = 0;
        for (int i = 2; i <= 50; i++)
            if (IsPrime(i)) sum += i;
        return sum;
    }
}