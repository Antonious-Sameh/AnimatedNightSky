/// <summary>
/// Holds all scene objects, updates them, and draws them in order (back to front).
/// Also owns the simulation state: pause and speed.
/// </summary>
public class Scene
{
    private readonly List<ISceneObject> _objects = new();

    public bool IsPaused { get; private set; }
    public float SpeedMultiplier { get; private set; } = 1f;

    public Scene()
    {
        // drawing order matters: first added = drawn first (behind)
        _objects.Add(new Sky());
        _objects.Add(new Stars());
        _objects.Add(new Moon());
        _objects.Add(new Cloud(-0.8f, 0.35f, 1.0f, 0.15f));   // medium speed
        _objects.Add(new Cloud(0.2f, 0.55f, 1.4f, 0.08f));    // slow
        _objects.Add(new Cloud(1.0f, 0.25f, 0.8f, 0.30f));    // fast
        _objects.Add(new Mountains());
    }

    public void TogglePause() => IsPaused = !IsPaused;

    public void ChangeSpeed(float delta)
    {
        SpeedMultiplier = Math.Clamp(SpeedMultiplier + delta, 0.25f, 4f);
    }

    public void Update(float deltaTime)
    {
        // when paused, time does not advance, so everything freezes
        float scaledTime = IsPaused ? 0f : deltaTime * SpeedMultiplier;
        foreach (var obj in _objects) obj.Update(scaledTime);
    }

    public void Draw(ShapeRenderer renderer)
    {
        foreach (var obj in _objects) obj.Draw(renderer);
    }
}