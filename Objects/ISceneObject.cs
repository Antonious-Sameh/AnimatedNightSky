/// <summary>
/// Every object in the scene implements this interface.
/// Update = move the object (uses deltaTime), Draw = render it.
/// </summary>
public interface ISceneObject
{
    void Update(float deltaTime);
    void Draw(ShapeRenderer renderer);
}