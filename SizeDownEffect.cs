public class SizeDownEffect : IEffect
{
    private Paddle paddle;

    public SizeDownEffect(Paddle paddle)
    {
        this.paddle = paddle;
    }

    public void ApplyEffect()
    {
        paddle.SizeDown();
    }
}