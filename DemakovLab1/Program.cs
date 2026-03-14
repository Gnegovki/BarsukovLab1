namespace DemakovLab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Работа 1";
            Console.WriteLine("C# — это современный, с открытым исходным кодом, объектно-ориентированный язык программирования");

            Console.WriteLine("Нажмите любую клавишу");
            Console.ReadLine();

            Console.WriteLine("C# — это современный,\nс открытым исходным кодом,\nобъектно-ориентированный\nязык программирования.");

            Console.WriteLine("Нажмит любую клавишу");
            Console.ReadLine();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("C# — это современный,");

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("с открытым исходным кодом,");

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("объектно-ориентированный");

            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("язык программирования.");

            Console.ResetColor();

            Console.WriteLine("Нажмите любую клавишу");
            Console.ReadLine();
        }
    }
}
