public class Menu
{
    public void RunMenu()
    {
        IController? secondPlayerController;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("Welcome to PONG!");
            Console.WriteLine("1. Play against each other");
            Console.WriteLine("2. Play against the computer");
            Console.WriteLine("Q. Quit");
            Console.Write("Select an option: ");

            ConsoleKey selection = Console.ReadKey(true).Key;
            if (selection == ConsoleKey.Q)
            {
                secondPlayerController = null;
                break;
            }
            if (selection == ConsoleKey.D1 || selection == ConsoleKey.NumPad1)
            {
                secondPlayerController = new InputController(ConsoleKey.O, ConsoleKey.L);
                break;
            }
            if (selection == ConsoleKey.D2 || selection == ConsoleKey.NumPad2)
            {
                secondPlayerController = new AIController();
                break;
            }
        }
        if (secondPlayerController == null)
            return;

        Table table = new Table(30, 50);
        InputController firstPlayerController = new InputController(ConsoleKey.W, ConsoleKey.S);
        Paddle paddle1 = new Paddle(table, 0, new int[5], firstPlayerController);
        Paddle paddle2 = new Paddle(table, table.width - 1, new int[5], secondPlayerController);
        Ball ball = new Ball(table, paddle1, paddle2);
        IEntity[] entities = { ball, paddle1, paddle2 };
        Score score = new Score();
        IEffect[] effects = { new SizeDownEffect(paddle1), new SizeDownEffect(paddle2), new SpeedUpEffect(ball) };

        Console.Clear();
        table.Render();
        new Game(entities, table, score, ball, effects).Run();
    }
}
