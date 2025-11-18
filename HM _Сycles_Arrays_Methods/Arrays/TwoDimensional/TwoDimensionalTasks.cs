namespace Arrays.TwoDimensional;

public static class TwoDimensionalTasks
{
    public static int SumMainDiagonal(int[,] matrix)
    {
        int sum = 0;
        int size = matrix.GetLength(0); 
        for (int i = 0; i < size; i++)
            sum += matrix[i, i];
        return sum;
    }

    public static long ProductOfColumn(int[,] matrix, int columnIndex)
    {
        long product = 1;
        int rows = matrix.GetLength(0);
        for (int i = 0; i < rows; i++)
            product *= matrix[i, columnIndex];
        return product;
    }

    public static int[,] Rotate90CounterClockwise(int[,] matrix)
    {
        int n = matrix.GetLength(0);
        int[,] rotated = new int[n, n];

        for (int i = 0; i < n; i++)
            for (int j = 0; j < n; j++)
                rotated[i, j] = matrix[j, n - 1 - i];

        return rotated;
    }

    public static void PrintMatrix(int[,] matrix)
    {
        int rows = matrix.GetLength(0);
        int cols = matrix.GetLength(1);
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
                Console.Write($"{matrix[i, j],4}");
            Console.WriteLine();
        }
    }
}