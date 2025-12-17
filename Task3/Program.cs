namespace Task3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Func<int , bool> isEven = (n) => n % 2 == 0;
            Func<int, bool> isPositive = (n) => n > 0;
            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{i} is Even? {isEven(i)}");
                Console.WriteLine($"{i} is isPositive {isPositive(i)}");
                Console.WriteLine();

            }

        }
    }
}
