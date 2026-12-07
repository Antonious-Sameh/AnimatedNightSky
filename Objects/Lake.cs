using OpenTK.Mathematics;

/// <summary>
/// The lake at the bottom of the scene: a water gradient, the mirrored mountains
/// (Reflection) and small ripple lines that drift sideways.
/// </summary>
public class Lake : ISceneObject
{
    private readonly DayNightCycle _dn;
    private readonly Mountains _mountains;
    private float _time;

    public Lake(DayNightCycle dn, Mountains mountains)
    {
        _dn = dn;
        _mountains = mountains;
    }

    public void Update(float deltaTime)
    {
        _time += deltaTime;
    }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);

        // ---- water surface (2 triangles with a gradient) ----
        Vector3 top = _dn.Mix(new Vector3(0.05f, 0.08f, 0.22f), new Vector3(0.35f, 0.65f, 0.90f));
        Vector3 bottom = _dn.Mix(new Vector3(0.02f, 0.03f, 0.10f), new Vector3(0.15f, 0.40f, 0.70f));

        float y0 = -1.05f, y1 = Mountains.ShoreY;
        r.DrawTriangle(new Vector2(-3f, y0), new Vector2(3f, y0), new Vector2(3f, y1), bottom, bottom, top);
        r.DrawTriangle(new Vector2(-3f, y0), new Vector2(3f, y1), new Vector2(-3f, y1), bottom, top, top);

        // ---- mirrored mountains ----
        _mountains.DrawReflection(r);

        // ---- ripples (Lines primitive) ----
        r.SetTransform(Matrix4.Identity);
        Vector3 rippleColor = _dn.Mix(new Vector3(0.25f, 0.30f, 0.55f), new Vector3(0.80f, 0.92f, 1.00f));

        for (int i = 0; i < 7; i++)
        {
            float y = Mountains.ShoreY - 0.07f - i * 0.045f;
            float length = 0.22f + 0.08f * (i % 3);
            float speed = 0.05f + 0.03f * (i % 3);
            float x = -2.2f + (_time * speed + i * 0.83f) % 4.4f;
            r.DrawLine(x, y, x + length, y, rippleColor);
        }
    }
}