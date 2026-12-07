using OpenTK.Mathematics;

/// <summary>
/// The moon at night, which turns into the sun during the day.
/// A halo of rays slowly Rotates around it.
/// </summary>
public class Moon : ISceneObject
{
    private readonly DayNightCycle _dn;

    public float X = 0.9f;
    public float Y = 0.6f;
    public float Radius = 0.14f;

    private float _angle;

    public Moon(DayNightCycle dn) { _dn = dn; }

    public void Update(float deltaTime)
    {
        _angle += 0.4f * deltaTime;
    }

    public void Draw(ShapeRenderer r)
    {
        // ---- rotating rays (Rotation matrix, then Translation) ----
        r.SetTransform(Matrix4.CreateRotationZ(_angle) * Matrix4.CreateTranslation(X, Y, 0f));

        Vector3 rayColor = _dn.Mix(new Vector3(0.90f, 0.90f, 0.65f), new Vector3(1.0f, 0.85f, 0.30f));
        int rays = 16;
        for (int i = 0; i < rays; i++)
        {
            float a = MathHelper.TwoPi * i / rays;
            float inner = Radius * 1.25f;
            float outer = Radius * (i % 2 == 0 ? 1.75f : 1.5f);
            r.DrawLine(MathF.Cos(a) * inner, MathF.Sin(a) * inner,
                       MathF.Cos(a) * outer, MathF.Sin(a) * outer, rayColor);
        }

        // ---- body ----
        r.SetTransform(Matrix4.Identity);

        Vector3 center = _dn.Mix(new Vector3(1.0f, 1.0f, 0.92f), new Vector3(1.0f, 0.95f, 0.45f));
        Vector3 edge = _dn.Mix(new Vector3(0.92f, 0.92f, 0.70f), new Vector3(1.0f, 0.70f, 0.20f));
        r.DrawCircle(X, Y, Radius, center, edge);

        // craters fade out when it becomes the sun
        Vector3 crater = Vector3.Lerp(new Vector3(0.80f, 0.80f, 0.62f), edge, _dn.DayAmount);
        r.DrawCircle(X - 0.04f, Y + 0.03f, 0.025f, crater, crater);
        r.DrawCircle(X + 0.05f, Y - 0.04f, 0.018f, crater, crater);

        // LineLoop primitive: a thin ring around the moon / sun
        Vector3 ring = _dn.Mix(new Vector3(0.75f, 0.75f, 0.60f), new Vector3(1.0f, 0.80f, 0.30f));
        r.DrawCircle(X, Y, Radius * 1.12f, ring, ring, filled: false);

    }
}