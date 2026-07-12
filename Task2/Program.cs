namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<string> tasks = new List<string>();

            for (int i = 1; i <= 5; i++)
            {
                Console.Write($"Enter task {i}: ");
                string task = Console.ReadLine();
                tasks.Add(task);
            }

            Console.WriteLine("--- Your To-Do List ---");
            int number = 1;
            foreach (string task in tasks)
            {
                Console.WriteLine($"{number}. {task}");
                number++;
            }

        }
    }
}
