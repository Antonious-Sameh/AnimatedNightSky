using OpenTK.Mathematics;

/// <summary>
/// The moon: a filled circle (TriangleFan) with two small craters.
/// </summary>
public class Moon : ISceneObject
{
    public float X = 0.9f;
    public float Y = 0.6f;
    public float Radius = 0.14f;

    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);

        // moon body
        r.DrawCircle(X, Y, Radius, new Vector3(1f, 1f, 0.92f), new Vector3(0.92f, 0.92f, 0.70f));

        // craters
        var crater = new Vector3(0.80f, 0.80f, 0.62f);
        r.DrawCircle(X - 0.04f, Y + 0.03f, 0.025f, crater, crater);
        r.DrawCircle(X + 0.05f, Y - 0.04f, 0.018f, crater, crater);
    }
}