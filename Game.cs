public class Game
{
    private IEntity[] entities = [];
    private Table table;
    private Score score;
    private Ball ball;
    private IEffect[] effects;
    private Random random = new Random();

    public Game(IEntity[] entities, Table table, Score score, Ball ball, IEffect[] effects)
    {
        this.entities = entities;
        this.table = table;
        this.ball = ball;
        this.score = score;
        this.effects = effects;
    }

    public void Run()
    {
        while (true)
        {
            ConsoleKey? key = null;
            if (Console.KeyAvailable)
            {
                key = Console.ReadKey(true).Key;
            }
            foreach (IEntity obj in entities)
            {
                obj.Update(key);
            }
            int scorer = ball.CheckGoal(table);
            if (scorer != 0)
            {
                score.AddPoint(scorer);
                ball.Reset(table);
            }
            foreach (IEntity obj in entities)
            {
                obj.Render(table);
            }
            foreach (IEffect e in effects)
            {
                if (random.Next(5000) == 0)
                {
                        e.ApplyEffect();
                }
            }
            score.Render(table);
            Thread.Sleep(50);
        }
    }
}