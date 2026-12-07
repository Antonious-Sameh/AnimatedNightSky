using OpenTK.Mathematics;

/// <summary>
/// Two layers of mountains (triangles) standing on the lake shore.
/// Can also draw a mirrored copy (Reflection) to appear in the water.
/// </summary>
public class Mountains : ISceneObject
{
    public const float ShoreY = -0.65f;          // the water line
    private const float ReflectionScale = 0.6f;  // reflection is a bit shorter

    private readonly DayNightCycle _dn;

    private readonly record struct Peak(float CenterX, float PeakY, float HalfWidth, bool Front);

    // back layer first, front layer last (drawn on top)
    private readonly Peak[] _peaks =
    {
        new(-1.3f,  0.15f, 0.95f, false),
        new(-0.3f,  0.28f, 0.85f, false),
        new( 0.7f,  0.12f, 0.95f, false),
        new( 1.6f,  0.24f, 0.95f, false),

        new(-1.6f, -0.08f, 1.00f, true),
        new(-0.5f, -0.22f, 0.80f, true),
        new( 0.4f, -0.05f, 0.90f, true),
        new( 1.4f, -0.18f, 0.90f, true),
    };

    public Mountains(DayNightCycle dn) { _dn = dn; }

    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);
        DrawPeaks(r, 1f);
    }

    /// <summary>
    /// Reflection transformation: mirror around the water line y = ShoreY.
    /// Order: move the line to y=0, flip Y with a negative scale, move back.
    /// </summary>
    public void DrawReflection(ShapeRenderer r)
    {
        Matrix4 reflect = Matrix4.CreateTranslation(0f, -ShoreY, 0f)
                        * Matrix4.CreateScale(1f, -ReflectionScale, 1f)
                        * Matrix4.CreateTranslation(0f, ShoreY, 0f);
        r.SetTransform(reflect);
        DrawPeaks(r, 0.55f);   // darker, like a reflection in water
    }

    private void DrawPeaks(ShapeRenderer r, float brightness)
    {
        Vector3 backBase = _dn.Mix(new Vector3(0.10f, 0.12f, 0.25f), new Vector3(0.30f, 0.45f, 0.55f)) * brightness;
        Vector3 backPeak = _dn.Mix(new Vector3(0.25f, 0.28f, 0.45f), new Vector3(0.70f, 0.80f, 0.90f)) * brightness;
        Vector3 frontBase = _dn.Mix(new Vector3(0.03f, 0.04f, 0.10f), new Vector3(0.12f, 0.30f, 0.20f)) * brightness;
        Vector3 frontPeak = _dn.Mix(new Vector3(0.08f, 0.10f, 0.20f), new Vector3(0.25f, 0.50f, 0.35f)) * brightness;

        foreach (var p in _peaks)
        {
            Vector3 b = p.Front ? frontBase : backBase;
            Vector3 t = p.Front ? frontPeak : backPeak;
            r.DrawTriangle(new Vector2(p.CenterX - p.HalfWidth, ShoreY),
                           new Vector2(p.CenterX + p.HalfWidth, ShoreY),
                           new Vector2(p.CenterX, p.PeakY),
                           b, b, t);
        }
    }
}