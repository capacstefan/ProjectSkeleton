namespace TheAdventure.Game;


public class Bird : Entity
{
    public const float BirdWidth = 48f;
    public const float BirdHeight = 36f;

    private const float Gravity = 1500f;       
    private const float FlapVelocity = -430f;  

    public float VelocityY { get; private set; }
    public bool IsAlive { get; private set; } = true;

    public Bird(float x, float y)
    {
        X = x;
        Y = y;
        Width = BirdWidth;
        Height = BirdHeight;
    }

    public void Flap()
    {
        if (!IsAlive) return;
        VelocityY = FlapVelocity; 
    }

    public void Kill() => IsAlive = false;

    public override void Update(float deltaSeconds)
    {
        VelocityY += Gravity * deltaSeconds;        
        Y += VelocityY * deltaSeconds;            
    }


// AI-generated
    public double RotationDegrees =>
        Math.Clamp(VelocityY * 0.08, -25.0, 70.0);
}
// end AI-generated