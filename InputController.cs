public class InputController : IController
{
    private ConsoleKey upKey;
    private ConsoleKey downKey;

    public InputController(ConsoleKey upKey, ConsoleKey downKey)
    {
        this.upKey = upKey;
        this.downKey = downKey;
    }

    public int GetDirection(ConsoleKey? key)
    {
        if (key == upKey)
            return -1;

        if (key == downKey)
            return 1;

        return 0;
    }
}
