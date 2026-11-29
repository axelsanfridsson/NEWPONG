public class Menu
{
    private readonly IController?[] secondPlayerControllers;

    public Menu(IController?[] secondPlayerControllers)
    {
        this.secondPlayerControllers = secondPlayerControllers;
    }

    public IController? RunMenu()
    {
        IController? secondPlayerController = null;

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
                Environment.Exit(0);

            if (selection == ConsoleKey.D1 || selection == ConsoleKey.NumPad1)
            {
                secondPlayerController = secondPlayerControllers[0];
                break;
            }

            if (selection == ConsoleKey.D2 || selection == ConsoleKey.NumPad2)
            {
                secondPlayerController = secondPlayerControllers[1];
                break;
            }
        }

        return secondPlayerController;
    }
}