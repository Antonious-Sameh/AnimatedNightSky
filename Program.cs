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
    private Scene _scene = null!;

    public MainWindow(GameWindowSettings g, NativeWindowSettings n) : base(g, n) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0f, 0f, 0f, 1f);

        string dir = Path.Combine(AppContext.BaseDirectory, "Shaders");
        _shader = new Shader(Path.Combine(dir, "shader.vert"), Path.Combine(dir, "shader.frag"));
        _renderer = new ShapeRenderer(_shader);
        _scene = new Scene();

        UpdateProjection();
    }

    // Keep circles round when the window size changes
    private void UpdateProjection()
    {
        float aspect = (float)Size.X / Size.Y;
        _renderer.SetProjection(Matrix4.CreateOrthographicOffCenter(-aspect, aspect, -1f, 1f, -1f, 1f));
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);
        if (KeyboardState.IsKeyDown(Keys.Escape)) Close();

        _scene.Update((float)e.Time);   // e.Time = deltaTime in seconds
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        _scene.Draw(_renderer);

        SwapBuffers();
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