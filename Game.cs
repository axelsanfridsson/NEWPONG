public class Game
{
    private IEntity[] entities = [];
    private Table table;
    private Score score;
    private IEffect[] effects;
    private Random random = new Random();

    public Game(IEntity[] entities, Table table, Score score, IEffect[] effects)
    {
        this.entities = entities;
        this.table = table;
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
                obj.Render();
            }
            foreach (IEntity obj in entities)
            {
                obj.Render();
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