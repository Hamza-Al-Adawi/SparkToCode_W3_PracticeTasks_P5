namespace Task6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> shoppingList = new List<string>();

            Console.WriteLine("Enter items one by one. Type 'done' when finished.");

            string input = "";
            while (input.ToLower() != "done")
            {
                Console.Write("Add item: ");
                input = Console.ReadLine();

                if (input.ToLower() != "done")
                {
                    shoppingList.Add(input);
                }
            }

            Console.WriteLine("Your Shopping List");
            foreach (string item in shoppingList)
            {
                Console.WriteLine($"• {item}");
            }

            Console.Write("Enter item to remove: ");
            string removeItem = Console.ReadLine();

            bool removed = shoppingList.Remove(removeItem);

            if (removed)
            {
                Console.WriteLine($"'{removeItem}' was removed.");
            }
            else
            {
                Console.WriteLine($"'{removeItem}' was not found in the list.");
            }

            Console.WriteLine("Updated Shopping List");
            foreach (string item in shoppingList)
            {
                Console.WriteLine($"• {item}");
            }

        }
    }
}

