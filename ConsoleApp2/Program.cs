namespace ConsoleApp2
{
    internal class Program
    {
        delegate double MathOperation(double x, double y);
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter firste number:");
                double x = double.Parse(Console.ReadLine());
                Console.WriteLine("Enter second number:");
                double y = double.Parse(Console.ReadLine());
                MathOperation add = (a, b) => a + b;
                MathOperation subtract = (a, b) => a - b;
                MathOperation multiply = (a, b) => a * b;
                MathOperation divide = (a, b) => b == 0 ? double.NaN : a / b;
                Console.WriteLine($"{x} + {y} = {add(x, y)}");
                Console.WriteLine($"{x} - {y} = {subtract(x, y)}");
                Console.WriteLine($"{x} * {y} = {multiply(x, y)}");
                Console.WriteLine($"{x} / {y} = {divide(x, y)}");
                Console.WriteLine();
           
            }
        }
    }

}
