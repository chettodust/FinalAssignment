namespace FinalAssignment;

public class Program
{
    public static void Main()
    {
        Console.SetWindowSize(80, 25);
        Console.SetBufferSize(80, 25);
        // to jest nowy ruch teoretycznie powinien dzialac nie dotykaj tego bo wszystko sie juz totalnie wysypie
        Console.CursorVisible = false;
        Dictionary<ConsoleKey, Vector2> directions = new Dictionary<ConsoleKey, Vector2>();
        directions[ConsoleKey.A] = new Vector2(-1, 0);
        directions[ConsoleKey.D] = new Vector2(1, 0);
        directions[ConsoleKey.W] = new Vector2(0, -1);
        directions[ConsoleKey.S] = new Vector2(0, 1);

        Map map = new Map();
        map.LoadFromFile("MapLevel1.txt");

        Item item = new Item('X', map);
        Item newItem = new Item('x', map);
        Item newitem2 = new Item('%', map);

        bool isPlaying = true;
        int x, y;
        Cell cell;

        do
        {
            y = Random.Shared.Next(map.GetHeight());
            x = Random.Shared.Next(map.GetRowWidth(y));

            cell = map.GetCell(x, y);

        } while (cell.Visuals == '#' ||
                 cell.Visuals == '|' ||
                 cell.IsOccupied());

        Vector2 startingPosition = new Vector2(x, y);
        Character hero = new Player('@', startingPosition, map, directions);

        startingPosition.X = 3;
        startingPosition.Y = 1;

        // Only this line changed
        Character anotherHero = new Npc('0', map);

        List<Character> characters = [hero, anotherHero];

        map.Display();
        

        while (isPlaying)
        {
            foreach (Character character in characters)
            {
                isPlaying = character.TakeTurn(map);
            }
        }
        

        // ConsoleKeyInfo keyInfo;
        // keyInfo = Console.ReadKey();
        //
        // Console.ReadKey();
        // if (keyInfo.Key == ConsoleKey.P)
        // {
        //     Console.Clear();
        //     Console.WriteLine("gg, bye bye");
        // }
        // to nie dziala i nigdy nie bedzie dzialac. [*] rip
    }
}