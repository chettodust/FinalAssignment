namespace FinalAssignment;

public class Inventory
{
    private List<Item> _items = [];

    public void Add(Item item)
    {
        _items.Add(item);
    }

  public void Display()
{
    int x = 30;
    int y = 0;

    Console.SetCursorPosition(x, y);
    Console.Write("INVENTORY");

    // Clear old inventory entries
    for (int i = 1; i <= 10; i++)
    {
        Console.SetCursorPosition(x, i);
        Console.Write("          ");
    }

    y = 1;

    foreach (Item item in _items)
    {
        Console.SetCursorPosition(x, y);
        Console.Write(item.GetAvatar());
        y++;
    }
}

    public void Hide()
    {
        int x = 30;
        for (int y = 0; y < _items.Count + 1; y++)
        {
            Console.SetCursorPosition(x,y);
            Console.WriteLine("                        ");
        }
    }

    public bool Has(char itemAvatar)
    {
        return _items.Any(Item => Item.GetAvatar() == itemAvatar);
    }
    
    public void RemoveItemByAvatar(char c)
    {
        for (var index = 0; index < _items.Count; index++)
        {
            var item = _items[index];
            if (item.GetAvatar() == c)
            {
                _items.Remove(item);
                break;
            }
        }
    }
}