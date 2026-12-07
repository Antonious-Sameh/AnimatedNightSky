/// <summary>
/// Holds all scene objects, updates them, and draws them in order (back to front).
/// Also owns the simulation state: pause, speed and day/night.
/// </summary>
public class Scene
{
    private readonly List<ISceneObject> _objects = new();
    private readonly DayNightCycle _dayNight = new();

    public bool IsPaused { get; private set; }
    public float SpeedMultiplier { get; private set; } = 1f;
    public bool IsDay => _dayNight.IsDay;

    public Scene()
    {
        var mountains = new Mountains(_dayNight);

        // drawing order matters: first added = drawn first (behind)
        _objects.Add(new Sky(_dayNight));
        _objects.Add(new Stars(_dayNight));
        _objects.Add(new Moon(_dayNight));
        _objects.Add(new Cloud(-0.8f, 0.35f, 1.0f, 0.15f, _dayNight));   // medium speed
        _objects.Add(new Cloud(0.2f, 0.55f, 1.4f, 0.08f, _dayNight));    // slow
        _objects.Add(new Cloud(1.0f, 0.25f, 0.8f, 0.30f, _dayNight));    // fast
        _objects.Add(mountains);
        _objects.Add(new Lake(_dayNight, mountains));
    }

    public void TogglePause() => IsPaused = !IsPaused;

    public void ToggleDayNight() => _dayNight.Toggle();

    public void ChangeSpeed(float delta)
    {
        SpeedMultiplier = Math.Clamp(SpeedMultiplier + delta, 0.25f, 4f);
    }

    public void Update(float deltaTime)
    {
        // the day/night transition uses real time, so pressing N works even while paused
        _dayNight.Update(deltaTime);

        // when paused, time does not advance, so everything else freezes
        float scaledTime = IsPaused ? 0f : deltaTime * SpeedMultiplier;
        foreach (var obj in _objects) obj.Update(scaledTime);
    }

    public void Draw(ShapeRenderer renderer)
    {
        foreach (var obj in _objects) obj.Draw(renderer);
    }
}