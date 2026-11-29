public class Score
{
    private int player1Score = 0;
    private int player2Score = 0;

    public void AddPoint(int player)
    {
        if (player == 1)
        {
            player1Score++;
        }
        else if (player == 2)
        {
            player2Score++;
        }

        if (player1Score == 11 || player2Score == 11)
        {
            Console.SetCursorPosition(0, 0);
            if (player1Score == 11)
            {
                Console.WriteLine("Player 1 wins!");
            }
            else
            {
                Console.WriteLine("Player 2 wins!");
            }
            Environment.Exit(0);
        }
    }

    public void Render(Table table)
    {
        string scoreText = $"Player 1: {player1Score} | Player 2: {player2Score}";
        int textStartPosition = (table.width - scoreText.Length) / 2;
        Console.SetCursorPosition(textStartPosition, 1);
        Console.Write(scoreText);
    }
}