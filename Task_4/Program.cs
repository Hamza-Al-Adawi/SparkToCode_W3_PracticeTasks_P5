namespace Task_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

        Queue<string> customers = new Queue<string>();

            for (int i = 1; i <= 3; i++)
        {
            Console.Write($"Enter customer {i} name: ");
            string name = Console.ReadLine();
            customers.Enqueue(name);
        }

        Console.WriteLine(" Serving Next Customer ");
        string served = customers.Dequeue();
        Console.WriteLine($"Now serving: {served}");

        }
    }
}
