namespace learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("What is the first test grade?");
            int test1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Test number 2?");
            int test2 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Test number 3?");
            int test3 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Test number 4?");
            int test4 = Convert.ToInt32(Console.ReadLine());

            int classAverage = (test1 + test2 + test3 + test4) /4;


            Console.WriteLine("The class average is" + classAverage);


        }
    }
}
