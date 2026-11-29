public class SpeedUpEffect : IEffect
{
    private Ball ball;
    public SpeedUpEffect(Ball ball)
    {
        this.ball = ball;
    }
    public void ApplyEffect()
    {
        ball.SpeedUp();
        
    }
}
