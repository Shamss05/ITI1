namespace ITI1
{
    internal class Program
    {
        static void Main(string[] args)
        {

        //1-----------------------------------------------------

            Console.Write("Enter a number: ");
            double number = double.Parse(Console.ReadLine());

            if (number > 0)
                Console.WriteLine("The number is positive");
            else if (number < 0)
                Console.WriteLine("The number is negative");
            else
                Console.WriteLine("The number is zero");

        //2-----------------------------------------------------

            Console.Write("Enter an integer: ");
            int num = int.Parse(Console.ReadLine());

            if (num % 2 == 0)
                Console.WriteLine("The number is even");
            else
                Console.WriteLine("The number is odd");

        //3-------------------------------------------------------

            Console.Write("Enter the length: ");
            double length = double.Parse(Console.ReadLine());

            Console.Write("Enter the width: ");
            double width = double.Parse(Console.ReadLine());

            if (length == width)
                Console.WriteLine("It is a square");
            else
                Console.WriteLine("It is a rectangle");

        }
    }
}
