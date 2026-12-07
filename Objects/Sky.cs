using OpenTK.Mathematics;

/// <summary>
/// Background sky: a rectangle made of 2 triangles with a vertical color gradient.
/// </summary>
public class Sky : ISceneObject
{
    private readonly Vector3 _topColor = new(0.02f, 0.03f, 0.12f);
    private readonly Vector3 _bottomColor = new(0.10f, 0.12f, 0.35f);

    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);

        Vector2 bl = new(-3f, -1f), br = new(3f, -1f);
        Vector2 tl = new(-3f, 1f), tr = new(3f, 1f);

        r.DrawTriangle(bl, br, tr, _bottomColor, _bottomColor, _topColor);
        r.DrawTriangle(bl, tr, tl, _bottomColor, _topColor, _topColor);
    }
}