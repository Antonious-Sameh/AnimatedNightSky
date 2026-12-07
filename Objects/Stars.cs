using OpenTK.Mathematics;

/// <summary>
/// A field of stars drawn with the Points primitive.
/// Positions are random but fixed (same seed every run).
/// </summary>
public class Stars : ISceneObject
{
    private readonly List<Vector2> _positions = new();
    private readonly List<float> _sizes = new();
    private readonly List<float> _brightness = new();

    public Stars(int count = 90, int seed = 42)
    {
        var rnd = new Random(seed);
        for (int i = 0; i < count; i++)
        {
            float x = rnd.NextSingle() * 4f - 2f;      // -2 .. 2
            float y = rnd.NextSingle() * 1.3f - 0.3f;  // -0.3 .. 1.0
            _positions.Add(new Vector2(x, y));
            _sizes.Add(2f + rnd.NextSingle() * 4f);
            _brightness.Add(0.5f + rnd.NextSingle() * 0.5f);
        }
    }

    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);
        for (int i = 0; i < _positions.Count; i++)
        {
            float b = _brightness[i];
            r.DrawPoint(_positions[i].X, _positions[i].Y, new Vector3(b, b, b * 0.9f), _sizes[i]);
        }
    }
}