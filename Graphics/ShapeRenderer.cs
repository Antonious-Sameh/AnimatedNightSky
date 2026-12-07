using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

/// <summary>
/// Draws basic shapes (point, line, triangle, circle, ellipse) using OpenGL primitives.
/// Each vertex = x, y, r, g, b.
/// </summary>
public class ShapeRenderer : IDisposable
{
    private readonly Shader _shader;
    private readonly int _vao;
    private readonly int _vbo;
    private readonly List<float> _data = new();   // vertices waiting to be drawn

    public ShapeRenderer(Shader shader)
    {
        _shader = shader;
        _vao = GL.GenVertexArray();
        _vbo = GL.GenBuffer();

        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);

        int stride = 5 * sizeof(float);
        GL.VertexAttribPointer(0, 2, VertexAttribPointerType.Float, false, stride, 0);
        GL.EnableVertexAttribArray(0);
        GL.VertexAttribPointer(1, 3, VertexAttribPointerType.Float, false, stride, 2 * sizeof(float));
        GL.EnableVertexAttribArray(1);
    }

    // ---------- matrices sent to the vertex shader ----------

    public void SetProjection(Matrix4 projection)
    {
        _shader.Use();
        _shader.SetMatrix4("uProjection", projection);
    }

    public void SetTransform(Matrix4 transform)
    {
        _shader.Use();
        _shader.SetMatrix4("uTransform", transform);
    }

    // ---------- internal helpers ----------

    private void AddVertex(float x, float y, Vector3 color)
    {
        _data.Add(x); _data.Add(y);
        _data.Add(color.X); _data.Add(color.Y); _data.Add(color.Z);
    }

    // Upload the collected vertices to the GPU and draw them with the given primitive
    private void Flush(PrimitiveType type)
    {
        float[] arr = _data.ToArray();
        _shader.Use();
        GL.BindVertexArray(_vao);
        GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
        GL.BufferData(BufferTarget.ArrayBuffer, arr.Length * sizeof(float), arr, BufferUsageHint.DynamicDraw);
        GL.DrawArrays(type, 0, arr.Length / 5);
        _data.Clear();
    }

    // ---------- public drawing functions ----------

    /// <summary>Primitive: Points</summary>
    public void DrawPoint(float x, float y, Vector3 color, float size = 4f)
    {
        GL.PointSize(size);
        AddVertex(x, y, color);
        Flush(PrimitiveType.Points);
    }

    /// <summary>Primitive: Lines</summary>
    public void DrawLine(float x1, float y1, float x2, float y2, Vector3 color)
    {
        AddVertex(x1, y1, color);
        AddVertex(x2, y2, color);
        Flush(PrimitiveType.Lines);
    }

    /// <summary>Primitive: Triangles (each vertex can have its own color)</summary>
    public void DrawTriangle(Vector2 a, Vector2 b, Vector2 c, Vector3 colA, Vector3 colB, Vector3 colC)
    {
        AddVertex(a.X, a.Y, colA);
        AddVertex(b.X, b.Y, colB);
        AddVertex(c.X, c.Y, colC);
        Flush(PrimitiveType.Triangles);
    }

    /// <summary>
    /// Ellipse using the parametric equation: x = cx + rx*cos(t), y = cy + ry*sin(t).
    /// Filled  -> TriangleFan (center color -> edge color gradient).
    /// Outline -> LineLoop.
    /// </summary>
    public void DrawEllipse(float cx, float cy, float rx, float ry,
                            Vector3 centerColor, Vector3 edgeColor,
                            bool filled = true, int segments = 64)
    {
        if (filled) AddVertex(cx, cy, centerColor);   // fan center

        // for the filled fan we go one extra step to close the shape
        int count = filled ? segments + 1 : segments;
        for (int i = 0; i < count; i++)
        {
            float t = MathHelper.TwoPi * i / segments;
            AddVertex(cx + rx * MathF.Cos(t), cy + ry * MathF.Sin(t), edgeColor);
        }

        Flush(filled ? PrimitiveType.TriangleFan : PrimitiveType.LineLoop);
    }

    /// <summary>Circle = ellipse with equal radii.</summary>
    public void DrawCircle(float cx, float cy, float r,
                           Vector3 centerColor, Vector3 edgeColor,
                           bool filled = true, int segments = 64)
    {
        DrawEllipse(cx, cy, r, r, centerColor, edgeColor, filled, segments);
    }

    public void Dispose()
    {
        GL.DeleteBuffer(_vbo);
        GL.DeleteVertexArray(_vao);
    }
}