namespace FinalAssignment;

public abstract class Character : GameObject
{
    protected Inventory _inventory;
    
    public Character(char avatar, Vector2 startingPosition, Map map)
        : base(avatar, startingPosition)
    {
        _inventory = new Inventory();

        Cell cell = map.GetCell(_position.X, _position.Y);
        cell.Occupant = this;
    }
    
    public bool Move(Vector2 direction, Map map)
    {
        return Move(direction.X, direction.Y);
    }
}