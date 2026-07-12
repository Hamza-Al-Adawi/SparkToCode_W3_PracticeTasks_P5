namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] myNum = { 1, 2, 3, 4, 5 };

            //fixed size of 5

            for (int i = 0; i < myNum.Length; i++)

                //i++ bcz then i[1], i[2].
            {
                // save the grades into the array

                Console.WriteLine("please Enter your grade: ");
                myNum[i] = Convert.ToInt32(Console.ReadLine());
            }
        }
    }
}
