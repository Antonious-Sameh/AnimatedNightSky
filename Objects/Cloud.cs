using OpenTK.Mathematics;

/// <summary>
/// A cloud built from several ellipses.
/// Animation: moves horizontally (Translation) and slowly "breathes" (Scaling).
/// Gets whiter during the day.
/// </summary>
public class Cloud : ISceneObject
{
    private const float WrapLimit = 2.4f;

    private readonly DayNightCycle _dn;

    public float X;
    public float Y;
    public float Scale;
    public float Speed;

    private float _time;

    public Cloud(float x, float y, float scale, float speed, DayNightCycle dn)
    {
        X = x; Y = y; Scale = scale; Speed = speed; _dn = dn;
    }

    public void Update(float deltaTime)
    {
        _time += deltaTime;
        X += Speed * deltaTime;
        if (X > WrapLimit) X = -WrapLimit;
    }

    public void Draw(ShapeRenderer r)
    {
        float pulse = 1f + 0.06f * MathF.Sin(_time * 1.5f + Y * 10f);
        r.SetTransform(Matrix4.CreateScale(Scale * pulse) * Matrix4.CreateTranslation(X, Y, 0f));

        Vector3 center = _dn.Mix(new Vector3(0.60f, 0.65f, 0.80f), new Vector3(1.00f, 1.00f, 1.00f));
        Vector3 edge = _dn.Mix(new Vector3(0.30f, 0.35f, 0.55f), new Vector3(0.80f, 0.88f, 1.00f));

        r.DrawEllipse(0.00f, 0.00f, 0.25f, 0.08f, center, edge);
        r.DrawEllipse(-0.18f, -0.02f, 0.18f, 0.06f, center, edge);
        r.DrawEllipse(0.20f, -0.02f, 0.20f, 0.07f, center, edge);
        r.DrawEllipse(0.00f, 0.07f, 0.15f, 0.08f, center, edge);
    }
}