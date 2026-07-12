namespace Task5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] grades = new int[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Enter grade {i + 1}: ");
                grades[i] = int.Parse(Console.ReadLine());
            }

            Array.Sort(grades);

            int lowest = grades[0];
            int highest = grades[4];

            int total = 0;
            foreach (int grade in grades)
            {
                total += grade;
            }
            double average = total / 5.0;

            Console.WriteLine(" Grade Summary ");
            Console.WriteLine($"Lowest grade:  {lowest}");
            Console.WriteLine($"Highest grade: {highest}");
            Console.WriteLine($"Average grade: {average}");
        }
    }
}
