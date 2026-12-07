using OpenTK.Mathematics;

/// <summary>
/// Shared day/night state. Every scene object asks this class for its colors,
/// so one toggle changes the whole scene smoothly.
/// Feature 2: Day and Night mode with a smooth transition.
/// </summary>
public class DayNightCycle
{
    private const float TransitionSeconds = 2.5f;

    private float _progress;   // linear value: 0 = full night, 1 = full day
    private float _target;     // where we are heading (0 or 1)

    public bool IsDay => _target > 0.5f;

    /// <summary>Eased value (smoothstep) so the change starts and ends gently.</summary>
    public float DayAmount => _progress * _progress * (3f - 2f * _progress);
    public float NightAmount => 1f - DayAmount;

    public void Toggle() => _target = IsDay ? 0f : 1f;

    public void Update(float deltaTime)
    {
        float step = deltaTime / TransitionSeconds;
        if (_progress < _target) _progress = MathF.Min(_progress + step, _target);
        else if (_progress > _target) _progress = MathF.Max(_progress - step, _target);
    }

    /// <summary>Blend between a night color and a day color.</summary>
    public Vector3 Mix(Vector3 night, Vector3 day) => Vector3.Lerp(night, day, DayAmount);

    // Sky gradient colors (top and bottom of the screen)
    public Vector3 SkyTop => Mix(new Vector3(0.02f, 0.03f, 0.12f), new Vector3(0.25f, 0.55f, 0.95f));
    public Vector3 SkyBottom => Mix(new Vector3(0.10f, 0.12f, 0.35f), new Vector3(0.75f, 0.88f, 1.00f));

    /// <summary>Sky color at a given height y (-1 bottom .. 1 top).</summary>
    public Vector3 SkyColorAt(float y)
    {
        float t = Math.Clamp((y + 1f) / 2f, 0f, 1f);
        return Vector3.Lerp(SkyBottom, SkyTop, t);
    }
}