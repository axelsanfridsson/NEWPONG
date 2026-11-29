public class Table
{
    public int Height;
    public int Width;

    public Table(int height, int width)
    {
        this.Height = height;
        this.Width = width;
    }
    
    public void Render()
    {
        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                Console.SetCursorPosition(x, y);
                if (y == 0 || y == Height - 1)
                    Console.Write("-");
            }
        }
    }
}