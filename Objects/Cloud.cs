using OpenTK.Mathematics;

/// <summary>
/// A cloud built from several ellipses.
/// Position and size are applied with a transformation matrix (translate + scale).
/// </summary>
public class Cloud : ISceneObject
{
    public float X;
    public float Y;
    public float Scale;
    public float Speed;   // used later for animation

    public Cloud(float x, float y, float scale, float speed)
    {
        X = x; Y = y; Scale = scale; Speed = speed;
    }

    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        // scale first, then translate
        r.SetTransform(Matrix4.CreateScale(Scale) * Matrix4.CreateTranslation(X, Y, 0f));

        var center = new Vector3(0.60f, 0.65f, 0.80f);
        var edge = new Vector3(0.30f, 0.35f, 0.55f);

        r.DrawEllipse(0.00f, 0.00f, 0.25f, 0.08f, center, edge);
        r.DrawEllipse(-0.18f, -0.02f, 0.18f, 0.06f, center, edge);
        r.DrawEllipse(0.20f, -0.02f, 0.20f, 0.07f, center, edge);
        r.DrawEllipse(0.00f, 0.07f, 0.15f, 0.08f, center, edge);
    }
}