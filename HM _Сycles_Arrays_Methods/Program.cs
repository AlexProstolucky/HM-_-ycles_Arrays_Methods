using Arrays.OneDimensional;
using Arrays.TwoDimensional;
using Cycles;
using Methods;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== ВИКОНАННЯ ВСІХ ЗАВДАНЬ ===\n");

        Console.WriteLine("1. Одновимірні масиви:");
        int[] arr = { 1, 2, 3, 4, 5, 4, 3, 2, 1 };
        Console.WriteLine($"   Середнє: {OneDimensionalTasks.Average(arr)}");
        Console.WriteLine($"   Паліндром: {OneDimensionalTasks.IsPalindrome(arr)}");

        Console.WriteLine("\n2. Цикли та математика:");
        CyclesTasks.PrintEvenNumbers1To20();
        Console.WriteLine($"   Сума 1..100 = {CyclesTasks.Sum1To100()}");

        Console.WriteLine("\n3. Методи:");
        Console.WriteLine($"   16 парне? → {MethodsTasks.IsEven(16)}");
        Console.WriteLine($"   Перевірка паліндрому: {MethodsTasks.IsPalindrome("А роза упала на лапу Азора")}");
        Console.WriteLine($"   3⁴ = {MethodsTasks.Power(3, 4)}");
        Console.WriteLine($"   2024 високосний? → {MethodsTasks.IsLeapYear(2024)}");

        Console.WriteLine("\nУсе виконано успішно!");
    }
}