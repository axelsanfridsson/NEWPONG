public class Ball : IEntity
{
    private int xposition;
    private int yposition;
    private int speed = 1;
    private int xdirection = 1;
    private int ydirection = 1;
    private Paddle paddle1;
    private Paddle paddle2;
    private Table table;
    private int previousx;
    private int previousy;

    public Ball(Table table, Paddle paddle1, Paddle paddle2)
    {
        xposition = table.width / 2;
        yposition = table.height / 2;
        this.paddle1 = paddle1;
        this.paddle2 = paddle2;
        this.table = table;
        this.previousx = xposition;
        this.previousy = yposition;
    }

    public void Update(ConsoleKey? key)
    {
        for (int step = 0; step < speed; step++)
        {
            xposition += xdirection;
            yposition += ydirection;
            if (yposition <= 0 || yposition >= table.height - 1)
            {
                ydirection *= -1;
            }

            if (paddle1.CheckCollision(xposition, yposition) ||
                paddle2.CheckCollision(xposition, yposition))
            {
                xdirection *= -1;
            }
        }
    }

    public void Render(Table table)
    {
        if (xposition >= 0 && xposition < table.width &&
            yposition > 0 && yposition < table.height - 1)
        {
            Console.SetCursorPosition(previousx, previousy);
            Console.Write(" ");
            Console.SetCursorPosition(xposition, yposition);
            Console.Write("O");
            previousx = xposition;
            previousy = yposition;
        }
    }

    public int CheckGoal(Table table)
    {
        if (xposition < 0)
        {
            return 2;
        }

        if (xposition >= table.width)
        {
            return 1;
        }

        return 0;
    }

    public void Reset(Table table)
    {
        xposition = table.width / 2;
        yposition = table.height / 2;

        xdirection *= -1;
        ydirection = 1;
    }

    public void SpeedUp()
    {
        speed++;
    }
}