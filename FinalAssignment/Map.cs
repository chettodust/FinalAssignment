namespace FinalAssignment;

public class Map
{
    public string[] Lines;

    public void LoadFromFile(string path)
    {
        Lines = File.ReadAllLines(path);
    }

    public void Draw()
    {
        foreach (string line in Lines)
        {
            Console.WriteLine(line);
        }
    }
}