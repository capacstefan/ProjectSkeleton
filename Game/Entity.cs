namespace TheAdventure.Game;

public readonly record struct Rect(float X, float Y, float W, float H)
{
    public bool Intersects(Rect other) =>
        X < other.X + other.W &&
        X + W > other.X &&
        Y < other.Y + other.H &&
        Y + H > other.Y;
}

public abstract class Entity
{
    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Width { get; protected set; }
    public float Height { get; protected set; }

    public Rect Bounds => new(X, Y, Width, Height);

    public abstract void Update(float deltaSeconds);
}