using OpenTK.Mathematics;

/// <summary>
/// A field of stars drawn with the Points primitive.
/// Feature 1: Twinkling - each star's brightness oscillates over time.
/// Stars fade into the sky color when it becomes day.
/// </summary>
public class Stars : ISceneObject
{
    private readonly DayNightCycle _dn;
    private readonly List<Vector2> _positions = new();
    private readonly List<float> _sizes = new();
    private readonly List<float> _brightness = new();
    private readonly List<float> _phase = new();
    private readonly List<float> _twinkleSpeed = new();
    private float _time;

    public Stars(DayNightCycle dn, int count = 90, int seed = 42)
    {
        _dn = dn;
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
        float night = _dn.NightAmount;
        if (night < 0.02f) return;   // full day: no stars

        r.SetTransform(Matrix4.Identity);
        for (int i = 0; i < _positions.Count; i++)
        {
            float twinkle = 0.65f + 0.35f * MathF.Sin(_time * _twinkleSpeed[i] + _phase[i]);
            float b = _brightness[i] * twinkle;
            var starColor = new Vector3(b, b, b * 0.9f);

            // fade: blend between the sky color behind the star and the star color
            Vector3 color = Vector3.Lerp(_dn.SkyColorAt(_positions[i].Y), starColor, night);
            r.DrawPoint(_positions[i].X, _positions[i].Y, color, _sizes[i]);
        }
    }
}