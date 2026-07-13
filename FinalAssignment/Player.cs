namespace FinalAssignment;

public class Player : Character
{
    private readonly Dictionary<ConsoleKey, Vector2> _inputMap;

    public Player(char avatar, Vector2 startingPosition, Map map,
        Dictionary<ConsoleKey, Vector2> inputMap)
        : base(avatar, startingPosition, map)
    {
        _inputMap = inputMap;
    }

    public override bool TakeTurn(Map map)
    {
        bool isPlaying = true;
        var input = Console.ReadKey(true);

        //Rozmowa z jutkiewiczem
        if (input.Key == ConsoleKey.E)
        {
            TryTalk(map);
            return true;
        }

      

        Console.SetCursorPosition(_position.X, _position.Y);
        Cell previousCell = map.GetCell(_position.X, _position.Y);

        if (_inputMap.ContainsKey(input.Key))
        {
            Vector2 direction = _inputMap[input.Key];

            bool moved = Move(direction.X, direction.Y, map);
            if (moved)
            {
                Cell currentCell = map.GetCell(_position.X, _position.Y);

                if (currentCell.HasItem())
                {
                    AddItem(currentCell.TakeItem());
                }

                previousCell.Leave();
                previousCell.Display();

                if (currentCell.Visuals == '>')
                {
                    map.LoadFromFile("MapLevel2.txt");
                    map.Display();
                }
            }
            if (moved)
            {
                previousCell.Leave();
                previousCell.Display();

                Cell currentCell = map.GetCell(_position.X, _position.Y);

                if (currentCell.Visuals == '>')
                {
                    map.LoadFromFile("MapLevel2.txt");
                    map.Display();
                }
            }
        }
        else
        {
            switch (input.Key)
            {
                case ConsoleKey.Q:
                    isPlaying = false;
                    break;

               
            }
        }

        Display();
        _inventory.Display();

        return isPlaying;
    }

    private void TryTalk(Map map)
    {
        Vector2[] directions =
        {
            new Vector2(-1, 0), // left
            new Vector2(1, 0),  // right
            new Vector2(0, -1), // up
            new Vector2(0, 1)   // down
        };

        foreach (Vector2 dir in directions)
        {
            int x = _position.X + dir.X;
            int y = _position.Y + dir.Y;

            if (x < 0 || y < 0 || y >= map.GetHeight() || x >= map.GetRowWidth(y))
                continue;

            Cell cell = map.GetCell(x, y);

            if (cell.Occupant is Npc)
            {
                Console.SetCursorPosition(0, 0);

                if (_inventory.Has('X') && _inventory.Has('%'))
                {
                    Console.Write("Wow ile kaucji!   Naciśnij dowolny przycisk aby zakończyć...");
                    Console.ReadKey();
                    Environment.Exit(0);
                }
                else
                {
                    Console.Write("Przynies mi wsztstkie przedmioty kaucyjne!");
                }

                return;
            }
        }
        
        // To jest dialog jak nickogo nie ma obok ciebie
        //ha ha rozumiem . NICKogo . heh.
        Console.SetCursorPosition(0, 0);
        Console.Write("But nobody came...           ");
    }
}