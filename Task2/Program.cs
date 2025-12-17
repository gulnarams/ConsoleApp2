namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {

           Console.WriteLine("Ad daxil et");
           string ad = Console.ReadLine();
                
           Action<string> salamAZ = (a) => Console.WriteLine($"Salam, {a}!");
           Action<string> salamEn = (a) => Console.WriteLine($"Hello, {a}!");
           Action<string> salamTR = (a) => Console.WriteLine($"Merhaba, {a}!");
           salamAZ(ad);
           salamEn(ad);
           salamTR(ad);
           
           
        }
    }
}
