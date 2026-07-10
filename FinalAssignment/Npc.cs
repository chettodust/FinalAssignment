namespace FinalAssignment;

public class Npc : Character
{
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
        Display();
        return true;
    }
}
