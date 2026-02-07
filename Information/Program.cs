namespace Information
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter number of rows: ");
            int rows = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter number of columns: ");
            int cols = Convert.ToInt32(Console.ReadLine());

        
            int[,] matrix = new int[rows, cols];

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"Enter value at position [{i},{j}]: ");
                    matrix[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }

            Console.WriteLine("\nMatrix entered:");

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    Console.Write(matrix[i, j] + "\t");
                }
                Console.WriteLine();
            }

            int maxValue = matrix[0, 0];
            int minValue = matrix[0, 0];
            int maxRow = 0, maxCol = 0;
            int minRow = 0, minCol = 0;

            for (int i = 0; i < rows; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] > maxValue)
                    {
                        maxValue = matrix[i, j];
                        maxRow = i;
                        maxCol = j;
                    }
                    if (matrix[i, j] < minValue)
                    {
                        minValue = matrix[i, j];
                        minRow = i;
                        minCol = j;
                    }
                }
            }

            Console.WriteLine($"\nMaximum value: {maxValue} at position [{maxRow},{maxCol}]");
            Console.WriteLine($"Minimum value: {minValue} at position [{minRow},{minCol}]");

            Console.ReadLine();
        }
    }
}
