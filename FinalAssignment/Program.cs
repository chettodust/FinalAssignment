namespace FinalAssignment;

public class Program
{
    public static void Main()
    {
        // to jest nowy ruch teoretycznie powinien dzialac nie dotykaj tego bo wszystko sie juz totalnie wysypie
        Console.CursorVisible = false;
        Dictionary<ConsoleKey, Vector2> directions = new Dictionary<ConsoleKey, Vector2>();
        directions[ConsoleKey.A] = new Vector2(-1, 0);
        directions[ConsoleKey.D] = new Vector2(1, 0);
        directions[ConsoleKey.W] = new Vector2(0, -1);
        directions[ConsoleKey.S] = new Vector2(0, 1);

        int x = 10;
        int y = 10;

        // Map map = new Map();
        // map.LoadFromFile("MapLevel1.txt");

        while (true)
        {
            Console.Clear();

            //map.Draw(x, y); 
            
            // ConsoleKeyInfo key = Console.ReadKey(true);
            //
            // switch (key.Key)    
            // {
            //     case ConsoleKey.W: y--; break;
            //     case ConsoleKey.S: y++; break;
            //     case ConsoleKey.A: x--; break;
            //     case ConsoleKey.D: x++; break;
            // }

            x = Math.Max(0, Math.Min(x, Console.WindowWidth - 1));
            y = Math.Max(0, Math.Min(y, Console.WindowHeight - 1));
        }
    }
}