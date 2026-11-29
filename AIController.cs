public class AIController : IController
{
    private Random random = new Random();

    public int GetDirection(ConsoleKey? key)
    {
        int randomNumber = random.Next(3);

        if (randomNumber == 0)
            return -1;

        if (randomNumber == 1)
            return 1;

        return 0;
    }
}