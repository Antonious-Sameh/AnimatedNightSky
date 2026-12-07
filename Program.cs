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
        UpdateTitle();
    }

    // Keep circles round when the window size changes
    private void UpdateProjection()
    {
        float aspect = (float)Size.X / Size.Y;
        _renderer.SetProjection(Matrix4.CreateOrthographicOffCenter(-aspect, aspect, -1f, 1f, -1f, 1f));
    }

    // Show the current state in the window title
    private void UpdateTitle()
    {
        string state = _scene.IsPaused ? "PAUSED" : "Playing";
        string time = _scene.IsDay ? "Day" : "Night";
        Title = $"Animated Night Sky | {time} | Speed x{_scene.SpeedMultiplier:0.00} | {state}";
    }

    protected override void OnUpdateFrame(FrameEventArgs e)
    {
        base.OnUpdateFrame(e);

        // ----- keyboard controls (IsKeyPressed = true only on the frame the key goes down) -----
        if (KeyboardState.IsKeyPressed(Keys.Escape)) Close();

        if (KeyboardState.IsKeyPressed(Keys.Space))   // pause / resume
        {
            _scene.TogglePause();
            UpdateTitle();
        }
        if (KeyboardState.IsKeyPressed(Keys.Up))      // faster
        {
            _scene.ChangeSpeed(0.25f);
            UpdateTitle();
        }
        if (KeyboardState.IsKeyPressed(Keys.Down))    // slower
        {
            _scene.ChangeSpeed(-0.25f);
            UpdateTitle();
        }
        if (KeyboardState.IsKeyPressed(Keys.N))       // day / night
        {
            _scene.ToggleDayNight();
            UpdateTitle();
        }

        // ----- animation: e.Time = seconds since the previous frame (deltaTime) -----
        _scene.Update((float)e.Time);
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