namespace FinalAssignment;

public class Cell
{
    public Character? Occupant;
    public char Visuals;
    public Item? Item { get; set; }

    public void Display()
    {
        if (IsOccupied())
        {
            Occupant!.Display();
        }
        else if (HasItem())
        {
            Item!.Display();
        }
        else
        {
            Console.Write(Visuals);
        }
    }

    public bool IsOccupied()
    {
        return Occupant != null;
    }

    public bool HasItem()
    {
        return Item != null;
    }

    public void PutItem(Item item)
    {
        Item = item;
    }

    public void Occupy(Character character)
    {
        Occupant = character;
    }
    public Item TakeItem()
    {
        Item temp = Item;
        Item = null;
        return temp;
    }

    public void Leave()
    {
        Occupant = null;
    }
}
