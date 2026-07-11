namespace FinalAssignment;

public class Map
{
    private Cell[][] _cells;

    public void LoadFromFile(string path)
    {
        string[] lines = File.ReadAllLines(path);
        _cells = new Cell[lines.Length][];

        for (int rowIndex = 0; rowIndex < lines.Length; rowIndex++)
        {
            string line = lines[rowIndex];
            _cells[rowIndex] = new Cell[line.Length];

            for (int columnIndex = 0; columnIndex < line.Length; columnIndex++)
            {
                _cells[rowIndex][columnIndex] = new Cell();
                _cells[rowIndex][columnIndex].Visuals = line[columnIndex];
            }
        }
    }

    public void Display()
    {
        Console.Clear();

        for (int y = 0; y < _cells.Length; y++)
        {
            for (int x = 0; x < _cells[y].Length; x++)
            {
                Console.SetCursorPosition(x, y);
                _cells[y][x].Display();
            }
        }
    }

    public Cell GetCell(int x, int y)
    {
        return _cells[y][x];
    }

    public int GetHeight()
    {
        return _cells.Length;
    }

    public int GetRowWidth(int row)
    {
        return _cells[row].Length;
    }
}