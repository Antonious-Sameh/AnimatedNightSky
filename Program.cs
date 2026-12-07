using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;

var settings = new NativeWindowSettings
{
    ClientSize = new Vector2i(900, 600),
    Title = "Animated Night Sky"
};

using var window = new MainWindow(GameWindowSettings.Default, settings);
window.Run();

class MainWindow : GameWindow
{
    private Shader _shader = null!;
    private ShapeRenderer _renderer = null!;

    public MainWindow(GameWindowSettings g, NativeWindowSettings n) : base(g, n) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.05f, 0.07f, 0.20f, 1.0f);

        string dir = Path.Combine(AppContext.BaseDirectory, "Shaders");
        _shader = new Shader(Path.Combine(dir, "shader.vert"), Path.Combine(dir, "shader.frag"));
        _renderer = new ShapeRenderer(_shader);

        UpdateProjection();
    }

    // Keep circles round: world X range depends on the window aspect ratio
    private void UpdateProjection()
    {
        float aspect = (float)Size.X / Size.Y;
        Matrix4 projection = Matrix4.CreateOrthographicOffCenter(-aspect, aspect, -1f, 1f, -1f, 1f);
        _renderer.SetProjection(projection);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        _renderer.SetTransform(Matrix4.Identity);

        // Triangles: a mountain
        _renderer.DrawTriangle(new Vector2(-1.2f, -1f), new Vector2(-0.4f, -1f), new Vector2(-0.8f, -0.2f),
                               new Vector3(0.2f, 0.2f, 0.3f), new Vector3(0.2f, 0.2f, 0.3f), new Vector3(0.5f, 0.5f, 0.6f));

        // TriangleFan: a moon (filled circle)
        _renderer.DrawCircle(-0.9f, 0.6f, 0.2f, new Vector3(1f, 1f, 0.9f), new Vector3(0.9f, 0.9f, 0.6f));

        // TriangleFan: filled ellipse (cloud body)
        _renderer.DrawEllipse(0.2f, 0.4f, 0.4f, 0.12f, new Vector3(1f, 1f, 1f), new Vector3(0.6f, 0.6f, 0.8f));

        // LineLoop: ellipse outline
        _renderer.DrawEllipse(0.9f, -0.3f, 0.4f, 0.2f, Vector3.One, Vector3.One, filled: false);

        // LineLoop: circle outline
        _renderer.DrawCircle(0.2f, -0.4f, 0.25f, Vector3.One, new Vector3(1f, 0.6f, 0.2f), filled: false);

        // Lines: a line
        _renderer.DrawLine(-1.4f, -0.6f, 1.4f, -0.8f, new Vector3(0.3f, 1f, 0.3f));

        // Points: some stars
        _renderer.DrawPoint(-0.2f, 0.8f, Vector3.One, 6f);
        _renderer.DrawPoint(0.5f, 0.7f, Vector3.One, 4f);
        _renderer.DrawPoint(1.1f, 0.85f, Vector3.One, 8f);

        SwapBuffers();
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        if (KeyboardState.IsKeyDown(Keys.Escape)) Close();
    }

    protected override void OnResize(ResizeEventArgs e)
    {
        base.OnResize(e);
        GL.Viewport(0, 0, Size.X, Size.Y);
        if (_renderer != null) UpdateProjection();
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        _renderer.Dispose();
        _shader.Dispose();
    }
}