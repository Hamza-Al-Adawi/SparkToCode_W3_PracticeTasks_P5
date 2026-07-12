namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> history = new Stack<string>();

            for (int i = 1; i <= 3; i++)
            {
                Console.Write($"Enter URL {i}: ");
                string url = Console.ReadLine();
                history.Push(url);
            }

            Console.WriteLine(" Pressing Back Button ");
            string previousPage = history.Pop();
            Console.WriteLine("");
            Console.WriteLine($"You went back to: {previousPage}");
        }
    }
}