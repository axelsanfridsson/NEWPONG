public class Paddle : IEntity
{
    private int xposition;
    private int yposition;
    private int[] paddleSize;
    private IController controller;
    private int[] previousPositions;
    private Table table;

    public Paddle(Table table, int xposition, int[] paddleSize, IController controller)
    {
        this.xposition = xposition;
        this.paddleSize = paddleSize;
        this.controller = controller;
        this.table = table;
        this.yposition = table.height / 2;
        paddleSize[0] = yposition;

        for (int i = 1; i < paddleSize.Length; i++)
        {
            paddleSize[i] = paddleSize[i - 1] + 1;
        }

        previousPositions = new int[paddleSize.Length];

        for (int i = 0; i < previousPositions.Length; i++)
        {
            previousPositions[i] = paddleSize[i];
        }
    }

    public void Update(ConsoleKey? key)
    {
        int direction = controller.GetDirection(key);
        if (direction == -1 && yposition > 1)
        {
            yposition--;

            for (int i = 0; i < paddleSize.Length; i++)
            {
                paddleSize[i]--;
            }
        }
        else if (direction == 1 && yposition + paddleSize.Length < table.height - 1)
        {
            yposition++;

            for (int i = 0; i < paddleSize.Length; i++)
            {
                paddleSize[i]++;
            }
        }
    }

    public bool CheckCollision(int ballX, int ballY)
    {
        if (ballX == xposition &&
            ballY >= yposition &&
            ballY < yposition + paddleSize.Length)
        {
            return true;
        }

        return false;
    }

    public void Render(Table table)
    {
        foreach (int position in previousPositions)
        {
            Console.SetCursorPosition(xposition, position);
            Console.Write(" ");
        }
        
        foreach (int position in paddleSize)
        {
            Console.SetCursorPosition(xposition, position);
            Console.Write("|");
        }

        for (int i = 0; i < paddleSize.Length; i++)
        {
            previousPositions[i] = paddleSize[i];
        }
    }

    public void SizeDown()
    {
        if (paddleSize.Length > 1)
        {
            int[] newSize = new int[paddleSize.Length - 1];
            Array.Copy(paddleSize, newSize, newSize.Length);
            paddleSize = newSize;
        }
    }
}