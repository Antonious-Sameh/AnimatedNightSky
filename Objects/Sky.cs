using OpenTK.Mathematics;

/// <summary>
/// Background sky: a rectangle made of 2 triangles with a vertical color gradient.
/// Colors come from DayNightCycle.
/// </summary>
public class Sky : ISceneObject
{
    private readonly DayNightCycle _dn;

    public Sky(DayNightCycle dn) { _dn = dn; }

    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);

        Vector3 top = _dn.SkyTop;
        Vector3 bottom = _dn.SkyBottom;

        Vector2 bl = new(-3f, -1f), br = new(3f, -1f);
        Vector2 tl = new(-3f, 1f), tr = new(3f, 1f);

        r.DrawTriangle(bl, br, tr, bottom, bottom, top);
        r.DrawTriangle(bl, tr, tl, bottom, top, top);
    }
}