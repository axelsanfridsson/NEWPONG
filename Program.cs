IController?[] secondPlayerControllers =
{new InputController(ConsoleKey.O, ConsoleKey.L), new AIController()};
Menu menu = new Menu(secondPlayerControllers);
IController? secondPlayerController = menu.RunMenu();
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