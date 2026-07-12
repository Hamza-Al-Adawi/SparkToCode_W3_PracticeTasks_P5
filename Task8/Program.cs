namespace Task8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stack<string> actions = new Stack<string>();

            Console.WriteLine("Enter actions one by one. Type 'stop' when finished.");

            string input = "";
            while (input.ToLower() != "stop")
            {
                Console.Write("Enter action: ");
                input = Console.ReadLine();

                if (input.ToLower() != "stop")
                {
                    actions.Push(input);
                }
            }

            Console.WriteLine(" Undoing Last 2 Actions ");

            if (actions.Count >= 2)
            {
                Console.WriteLine($"Undo: {actions.Pop()}");
                Console.WriteLine($"Undo: {actions.Pop()}");
            }
            else if (actions.Count == 1)
            {
                Console.WriteLine($"Undo: {actions.Pop()}");
                Console.WriteLine("No more actions to undo.");
            }
            else
            {
                Console.WriteLine("No actions to undo.");
            }

            Console.WriteLine(" Remaining Actions ");

            if (actions.Count == 0)
            {
                Console.WriteLine("Nothing left in history.");
            }
            else
            {
                foreach (string action in actions)
                {
                    Console.WriteLine($"• {action}");
                }
            }
        }
    }
}
