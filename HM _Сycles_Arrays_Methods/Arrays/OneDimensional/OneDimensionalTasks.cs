namespace Arrays.OneDimensional;

public static class OneDimensionalTasks
{
    public static double Average(int[] arr)
    {
        if (arr.Length == 0) return 0;
        return arr.Average(); 
    }

    public static bool IsPalindrome(int[] arr)
    {
        int left = 0, right = arr.Length - 1;
        while (left < right)
        {
            if (arr[left] != arr[right]) return false;
            left++;
            right--;
        }
        return true;
    }
    public static IEnumerable<int> GetEvenNumbers(int[] arr)
    {
        return arr.Where(x => x % 2 == 0);
    }
    public static int SumOfPositive(int[] arr)
        => arr.Where(x => x > 0).Sum();

    public static int FirstIndexOf(int[] arr, int value)
        => Array.IndexOf(arr, value); 

    public static long ProductOfNegative(int[] arr)
    {
        long result = 1;
        bool hasNegative = false;
        foreach (int x in arr)
        {
            if (x < 0)
            {
                result *= x;
                hasNegative = true;
            }
        }
        return hasNegative ? result : 0; 
    }
}