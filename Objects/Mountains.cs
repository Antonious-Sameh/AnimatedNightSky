using OpenTK.Mathematics;

/// <summary>
/// Two layers of mountains (triangles): a lighter back layer and a darker front layer.
/// </summary>
public class Mountains : ISceneObject
{
    public void Update(float deltaTime) { }

    public void Draw(ShapeRenderer r)
    {
        r.SetTransform(Matrix4.Identity);

        // back layer
        var backBase = new Vector3(0.10f, 0.12f, 0.25f);
        var backPeak = new Vector3(0.25f, 0.28f, 0.45f);
        Peak(r, -1.3f, -0.05f, 0.9f, backBase, backPeak);
        Peak(r, -0.3f, 0.10f, 0.8f, backBase, backPeak);
        Peak(r, 0.7f, -0.02f, 0.9f, backBase, backPeak);
        Peak(r, 1.6f, 0.08f, 0.9f, backBase, backPeak);

        // front layer
        var frontBase = new Vector3(0.03f, 0.04f, 0.10f);
        var frontPeak = new Vector3(0.08f, 0.10f, 0.20f);
        Peak(r, -1.6f, -0.40f, 1.0f, frontBase, frontPeak);
        Peak(r, -0.5f, -0.55f, 0.8f, frontBase, frontPeak);
        Peak(r, 0.4f, -0.38f, 0.9f, frontBase, frontPeak);
        Peak(r, 1.4f, -0.50f, 0.9f, frontBase, frontPeak);
    }

    // One mountain = one triangle, base at the bottom of the screen
    private static void Peak(ShapeRenderer r, float centerX, float peakY, float halfWidth,
                             Vector3 baseColor, Vector3 peakColor)
    {
        r.DrawTriangle(new Vector2(centerX - halfWidth, -1.05f),
                       new Vector2(centerX + halfWidth, -1.05f),
                       new Vector2(centerX, peakY),
                       baseColor, baseColor, peakColor);
    }
}