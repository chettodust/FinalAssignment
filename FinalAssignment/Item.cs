namespace FinalAssignment;

public class Item : GameObject
{
    public Item(char avatar, Map map)
        : base(avatar, GetRandomPosition(map))
    {
        Cell cell = map.GetCell(_position.X, _position.Y);
        cell.PutItem(this);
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
                 cell.IsOccupied() ||
                 cell.HasItem());

        return new Vector2(x, y);
    }
}