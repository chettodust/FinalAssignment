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
        int x = Math.Max(0, Console.BufferWidth - 50);
        int y = 0;

        // Draw the title
        if (y < Console.BufferHeight)
        {
            Console.SetCursorPosition(x, y);
            Console.Write("INVENTORY");
        }

        // Draw the items
        y++;

        foreach (Item item in _items)
        {
            if (y >= Console.BufferHeight)
                break;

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

    public void ThrowOut()
    {
        Console.SetCursorPosition(0, 9);
        Console.Write("Choose item to discard. First item = 0, second = 1 etc.");
        
        if (int.TryParse(Console.ReadLine(), out int choice))
        {
            choice--;
            
            if (choice >= 0 && choice < _items.Count)
            {
                Item removedItem = _items[choice];
                ;

                _items.RemoveAt(choice);

                Console.WriteLine("Your item has been discarded.");
            }
            else
            {
                Console.WriteLine("That item doesn't exist.");
            }
        }
        else
        {
            Console.WriteLine("Enter a valid number.");
        }
    }
}