using OpenTK.Mathematics;

/// <summary>
/// A field of stars drawn with the Points primitive.
/// Feature 1: Twinkling - each star's brightness oscillates over time.
/// </summary>
public class Stars : ISceneObject
{
    private readonly List<Vector2> _positions = new();
    private readonly List<float> _sizes = new();
    private readonly List<float> _brightness = new();
    private readonly List<float> _phase = new();          // each star starts at a different point of the wave
    private readonly List<float> _twinkleSpeed = new();   // each star twinkles at a different speed
    private float _time;

    public Stars(int count = 90, int seed = 42)
    {
        var rnd = new Random(seed);
        for (int i = 0; i < count; i++)
        {
            float x = rnd.NextSingle() * 4f - 2f;
            float y = rnd.NextSingle() * 1.3f - 0.3f;
            _positions.Add(new Vector2(x, y));
            _sizes.Add(2f + rnd.NextSingle() * 4f);
            _brightness.Add(0.5f + rnd.NextSingle() * 0.5f);
            _phase.Add(rnd.NextSingle() * MathHelper.TwoPi);
            _twinkleSpeed.Add(1.5f + rnd.NextSingle() * 3f);
        }
    }

    public void Update(float deltaTime)
    {
        _time += deltaTime;
    }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);
        for (int i = 0; i < _positions.Count; i++)
        {
            // sine wave between 0.30 and 1.00
            float twinkle = 0.65f + 0.35f * MathF.Sin(_time * _twinkleSpeed[i] + _phase[i]);
            float b = _brightness[i] * twinkle;
            r.DrawPoint(_positions[i].X, _positions[i].Y, new Vector3(b, b, b * 0.9f), _sizes[i]);
        }
    }
}