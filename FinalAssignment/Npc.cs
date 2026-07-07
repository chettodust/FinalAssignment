namespace FinalAssignment;

public class Npc : Character
{
    private readonly List<Vector2> availableDirections =
    [
        new Vector2(-1, 0), // Left
        new Vector2(1, 0),  // Right
        new Vector2(0, -1), // Up
        new Vector2(0, 1)   // Down
    ];

    public Npc(char avatar, Vector2 startingPosition, Map map)
        : base(avatar, startingPosition, map)
    {
    }

    public override bool TakeTurn(Map map)
    {
        Console.SetCursorPosition(_position.X, _position.Y);
        Cell previousCell = map.GetCell(_position.X, _position.Y);

        int index = Random.Shared.Next(availableDirections.Count);
        Vector2 direction = availableDirections[index];

        if (Move(direction.X, direction.Y, map))
        {
            previousCell.Leave();
            previousCell.Display();
        }

        Display();
        return true;
    }
}