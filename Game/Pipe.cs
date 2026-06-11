namespace TheAdventure.Game;

public sealed class Pipe : Entity
{
    public const float PipeWidth = 70f;
    public const float Speed = 180f; 

    public float GapTop { get; set; }
    public float GapHeight { get; }

    public bool Scored { get; set; }

    public Pipe(float x, float gapTop, float gapHeight, float groundY)
    {
        X = x;
        Y = 0;
        Width = PipeWidth;
        Height = groundY;
        GapTop = gapTop;
        GapHeight = gapHeight;
    }

    public Rect TopBounds => new(X, 0, PipeWidth, GapTop);
    public Rect BottomBounds => new(X, GapTop + GapHeight, PipeWidth, Height - (GapTop + GapHeight));

    public bool IsOffscreen => X + PipeWidth < 0;

    public override void Update(float deltaSeconds)
    {
        X -= Speed * deltaSeconds;
    }
}
