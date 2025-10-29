namespace _7._2_Loops
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Console.WriteLine("Hello, World!");

            //Console.WriteLine("Type a message, and Ill display it five times.");
            //Console.WriteLine("Message: ");
            //String message = Console.ReadLine();
            ////count from, count to, count by
            //for (int i = 1; i <= 5; i = i + 1)
            //{
            //    Console.WriteLine(i + ". " + message);
            //}
            //Console.ReadLine();

            //Asignment 1 
            //Console.WriteLine("The rocket will be blasting off in 10 seconds!");
            ////count from, count to, count by
            //for (int i = 10; i >= 0; i = i - 1)
            //{
            //    Console.WriteLine(i + ". ");
            //}
            //Console.WriteLine("Blast off!");
            //Console.ReadLine();

            //Asignment 2
            //count from, count to, count by
            Console.WriteLine("X values = ");
            for (int i = -10; i <= 10; i = i + 2)
            {
                Console.WriteLine(i + ". ");
            }
            Console.WriteLine();

            Console.WriteLine("X        Y");
            Console.WriteLine("-----------");
            for (int i = -10; i <= 10; i = i + 2)
            {
                Console.WriteLine(i + "\t" + i*i);
            }

        }
    }
}
