namespace StudentsAverage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int students = 4;
            int subjects = 3;

            double[,] calificaciones = new double[students, subjects];

            for (int i = 0; i < students; i++)
            {
                Console.WriteLine($"ingresa las calificaciones del estudiante {i + 1}:");
                for (int j = 0; j < subjects; j++)
                {
                    Console.Write($"asignatura {j + 1}: ");
                    calificaciones[i, j] = Convert.ToDouble(Console.ReadLine());
                }
            }

            Console.WriteLine("Promedio de cada estudiante:");
            for (int i = 0; i < students; i++)
            {
                double promedio = Enumerable.Range(0, subjects)
                                            .Select(j => calificaciones[i, j])
                                            .Average();
                Console.WriteLine($"Estudiante {i + 1}: {promedio:F2}");
            }

            Console.WriteLine();

            Console.WriteLine("Promedio de cada asignatura:");
            for (int j = 0; j < subjects; j++)
            {
                double average = Enumerable.Range(0, students)
                                           .Select(i => calificaciones[i, j])
                                           .Average();
                Console.WriteLine($"Asignatura {j + 1}: {average:F2}");
            }

            Console.ReadLine();
        }
    }

}