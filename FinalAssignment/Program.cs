namespace FinalAssignment;

public class Program
{
    //Console.WriteLine("Hello, World!");
    public static void Main()
    {
        Console.CursorVisible = false;

        int x = 10;
        int y = 10;

        Map map = new Map();
        map.LoadFromFile("MapLevel1.txt");

        while (true)
        {
            Console.Clear();

            map.Draw(x, y); 

            ConsoleKeyInfo key = Console.ReadKey(true);

            switch (key.Key)
            {
                case ConsoleKey.W: y--; break;
                case ConsoleKey.S: y++; break;
                case ConsoleKey.A: x--; break;
                case ConsoleKey.D: x++; break;
            }

            x = Math.Max(0, Math.Min(x, Console.WindowWidth - 1));
            y = Math.Max(0, Math.Min(y, Console.WindowHeight - 1));
        }
    }
}