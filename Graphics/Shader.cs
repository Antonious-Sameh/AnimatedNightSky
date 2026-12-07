using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

/// <summary>
/// كلاس بيقرأ ملفات الـ Shaders ويبنيها ويشغلها
/// </summary>
public class Shader : IDisposable
{
    public int Handle { get; }

    public Shader(string vertPath, string fragPath)
    {
        int vs = Compile(ShaderType.VertexShader, File.ReadAllText(vertPath));
        int fs = Compile(ShaderType.FragmentShader, File.ReadAllText(fragPath));

        // ندمج الاتنين في برنامج واحد
        Handle = GL.CreateProgram();
        GL.AttachShader(Handle, vs);
        GL.AttachShader(Handle, fs);
        GL.LinkProgram(Handle);

        GL.GetProgram(Handle, GetProgramParameterName.LinkStatus, out int ok);
        if (ok == 0) throw new Exception("Link error: " + GL.GetProgramInfoLog(Handle));

        GL.DeleteShader(vs);
        GL.DeleteShader(fs);
    }

    // بيترجم كود الـ Shader ويطلّع الخطأ لو فيه غلطة
    private static int Compile(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);

        GL.GetShader(shader, ShaderParameter.CompileStatus, out int ok);
        if (ok == 0) throw new Exception(type + " error: " + GL.GetShaderInfoLog(shader));
        return shader;
    }

    public void Use() => GL.UseProgram(Handle);

    // بنبعت مصفوفة للـ Shader
    public void SetMatrix4(string name, Matrix4 matrix)
    {
        int location = GL.GetUniformLocation(Handle, name);
        GL.UniformMatrix4(location, false, ref matrix);
    }

    public void Dispose() => GL.DeleteProgram(Handle);
}