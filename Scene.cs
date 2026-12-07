/// <summary>
/// Holds all scene objects, updates them, and draws them in order (back to front).
/// </summary>
public class Scene
{
    private readonly List<ISceneObject> _objects = new();

    public Scene()
    {
        // drawing order matters: first added = drawn first (behind)
        _objects.Add(new Sky());
        _objects.Add(new Stars());
        _objects.Add(new Moon());
        _objects.Add(new Cloud(-0.8f, 0.35f, 1.0f, 0.10f));
        _objects.Add(new Cloud(0.2f, 0.55f, 1.4f, 0.05f));
        _objects.Add(new Cloud(1.0f, 0.25f, 0.8f, 0.18f));
        _objects.Add(new Mountains());
    }

    public void Update(float deltaTime)
    {
        foreach (var obj in _objects) obj.Update(deltaTime);
    }

    public void Draw(ShapeRenderer renderer)
    {
        foreach (var obj in _objects) obj.Draw(renderer);
    }
}