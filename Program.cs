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
    private int _vao;
    private int _vbo;

    // كل نقطة: x, y, ثم r, g, b
    private readonly float[] _vertices =
    {
        -0.5f, -0.5f,   1f, 0f, 0f,   // أحمر
         0.5f, -0.5f,   0f, 1f, 0f,   // أخضر
         0.0f,  0.5f,   0f, 0f, 1f    // أزرق
    };

    public MainWindow(GameWindowSettings g, NativeWindowSettings n) : base(g, n) { }

    protected override void OnLoad()
    {
        base.OnLoad();
        GL.ClearColor(0.05f, 0.07f, 0.20f, 1.0f);

        // نحمّل الـ Shaders
        string dir = Path.Combine(AppContext.BaseDirectory, "Shaders");
        _shader = new Shader(Path.Combine(dir, "shader.vert"), Path.Combine(dir, "shader.frag"));

        // نرفع بيانات المثلث لكارت الشاشة
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, _vertices.Length * sizeof(float),
                      _vertices, BufferUsageHint.StaticDraw);

        // location 0 = المكان (2 أرقام)، location 1 = اللون (3 أرقام)
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, 5 * sizeof(float), 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, 5 * sizeof(float), 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    protected override void OnRenderFrame(FrameEventArgs e)
    {
        base.OnRenderFrame(e);
        GL.Clear(ClearBufferMask.ColorBufferBit);

        _shader.Use();
        _shader.SetMatrix4("uTransform", Matrix4.Identity); // مفيش تحويل لسه
        GL.BindVertexArray(_vao);
        GL.DrawArrays(PrimitiveType.Triangles, 0, 3);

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
    }

    protected override void OnUnload()
    {
        base.OnUnload();
        _shader.Dispose();
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
    }
}