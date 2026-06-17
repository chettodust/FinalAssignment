namespace FinalAssignment;

public class Map
{
    public string[] Lines;

    public void LoadFromFile(string path)
    {
        Lines = File.ReadAllLines(path);
    }

    public void Draw(int playerX, int playerY)
    {
        for (int y = 0; y < Lines.Length; y++)
        {
            for (int x = 0; x < Lines[y].Length; x++)
            {
                if (x == playerX && y == playerY)
                {
                    Console.Write("@");
                }
                else
                {
                    Console.Write(Lines[y][x]);
                }
            }
            Console.WriteLine();
        }
    }
}