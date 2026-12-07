using OpenTK.Mathematics;

/// <summary>
/// A cloud built from several ellipses.
/// Animation: moves horizontally (Translation) and slowly "breathes" (Scaling).
/// </summary>
public class Cloud : ISceneObject
{
    private const float WrapLimit = 2.4f;   // when the cloud leaves the screen it re-enters from the other side

    public float X;
    public float Y;
    public float Scale;
    public float Speed;     // units per second (different for each cloud)

    private float _time;

    public Cloud(float x, float y, float scale, float speed)
    {
        X = x; Y = y; Scale = scale; Speed = speed;
    }

    public void Update(float deltaTime)
    {
        _time += deltaTime;
        X += Speed * deltaTime;               // distance = speed * time
        if (X > WrapLimit) X = -WrapLimit;
    }

    public void Draw(ShapeRenderer r)
    {
        // gentle size pulse (Y is used as a phase offset so clouds don't pulse together)
        float pulse = 1f + 0.06f * MathF.Sin(_time * 1.5f + Y * 10f);

        // scale first, then translate
        r.SetTransform(Matrix4.CreateScale(Scale * pulse) * Matrix4.CreateTranslation(X, Y, 0f));

        var center = new Vector3(0.60f, 0.65f, 0.80f);
        var edge = new Vector3(0.30f, 0.35f, 0.55f);

        r.DrawEllipse(0.00f, 0.00f, 0.25f, 0.08f, center, edge);
        r.DrawEllipse(-0.18f, -0.02f, 0.18f, 0.06f, center, edge);
        r.DrawEllipse(0.20f, -0.02f, 0.20f, 0.07f, center, edge);
        r.DrawEllipse(0.00f, 0.07f, 0.15f, 0.08f, center, edge);
    }
}