namespace FinalAssignment;

public class Npc : Character
{
    private readonly Vector2[] directions =
    {
        new Vector2(-1, 0), // left
        new Vector2(1, 0), // right
        new Vector2(0, -1), // up
        new Vector2(0, 1) // down
    };

    public Npc(char avatar, Map map)
        : base(avatar, GetRandomPosition(map), map)
    {
    }

    private static Vector2 GetRandomPosition(Map map)
    {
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

        return new Vector2(x, y);
    }

    public override bool TakeTurn(Map map)
    {
        Console.SetCursorPosition(_position.X, _position.Y);
        Cell previousCell = map.GetCell(_position.X, _position.Y);

        int index = Random.Shared.Next(directions.Length);
        Vector2 direction = directions[index];

        bool moved = Move(direction.X, direction.Y, map);

        if (moved)
        {
            previousCell.Leave();
            previousCell.Display();
        }

        Display();

        return true;
    }
}
