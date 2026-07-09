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
        
        Map map = new Map();
        map.LoadFromFile("MapLevel1.txt");
        
        Item item = new Item('*', new Vector2(5, 5), map);
        Item item2 = new Item('&', new Vector2(0, 5), map);
        
        bool isPlaying = true;
        Vector2 startingPosition = new Vector2(2, 4);
        Character hero = new Player('@', startingPosition, map, directions);
        startingPosition.X = 3;
        startingPosition.Y = 1;
        Character anotherHero = new Npc('☻', startingPosition, map);
        List <Character> characters = [hero, anotherHero];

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
