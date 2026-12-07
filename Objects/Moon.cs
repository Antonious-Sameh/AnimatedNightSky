using OpenTK.Mathematics;

/// <summary>
/// The moon: filled circle with craters, plus a halo of rays that slowly Rotates.
/// </summary>
public class Moon : ISceneObject
{
    public float X = 0.9f;
    public float Y = 0.6f;
    public float Radius = 0.14f;

    private float _angle;   // current rotation angle in radians

    public void Update(float deltaTime)
    {
        _angle += 0.4f * deltaTime;   // 0.4 radians per second
    }

    public void Draw(ShapeRenderer r)
    {
        // ---- rotating rays (Rotation matrix, then Translation) ----
        r.SetTransform(Matrix4.CreateRotationZ(_angle) * Matrix4.CreateTranslation(X, Y, 0f));

        int rays = 16;
        var rayColor = new Vector3(0.90f, 0.90f, 0.65f);
        for (int i = 0; i < rays; i++)
        {
            float a = MathHelper.TwoPi * i / rays;
            float inner = Radius * 1.25f;
            float outer = Radius * (i % 2 == 0 ? 1.75f : 1.5f);   // alternate long/short rays
            r.DrawLine(MathF.Cos(a) * inner, MathF.Sin(a) * inner,
                       MathF.Cos(a) * outer, MathF.Sin(a) * outer, rayColor);
        }

        // ---- moon body (drawn in world coordinates) ----
        r.SetTransform(Matrix4.Identity);
        r.DrawCircle(X, Y, Radius, new Vector3(1f, 1f, 0.92f), new Vector3(0.92f, 0.92f, 0.70f));

        var crater = new Vector3(0.80f, 0.80f, 0.62f);
        r.DrawCircle(X - 0.04f, Y + 0.03f, 0.025f, crater, crater);
        r.DrawCircle(X + 0.05f, Y - 0.04f, 0.018f, crater, crater);
    }
}