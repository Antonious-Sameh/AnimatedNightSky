# Animated Night Sky – Interactive 2D Simulation

A 2D interactive computer graphics project built with **C#**, **OpenTK** and **OpenGL**.
It shows a night sky with a moon, twinkling stars, three moving clouds, mountains and a lake
that reflects the mountains. The user can pause the scene, change its speed and switch
between day and night.

**Course:** Computer Graphics (IT381) – Minia University
**Team:** Night Sky Developers
**Team ID:** TEAM-6A4E322198D1444D
**Supervisor:** Dr. Mohamed Hossam Elmasry

## Team

| Name | Role |
|------|------|
| Antonious Sameh | Team Leader & Graphics Programming |
| Peter Eid | Animation & Graphics Assistant |
| Amir Michel | Testing & Documentation |

## How to run

1. Install the **.NET SDK** (this project targets `net11.0`).
2. Clone the repository:
   ```
   git clone https://github.com/Antonious-Sameh/AnimatedNightSky.git
   cd AnimatedNightSky
   ```
3. Run:
   ```
   dotnet run
   ```

## Controls

| Key | Action |
|-----|--------|
| Space | Pause / resume the animation |
| Up arrow | Increase animation speed |
| Down arrow | Decrease animation speed |
| N | Switch between day and night (smooth transition) |
| Esc | Exit |

## Requirements checklist

| Requirement | Where it is implemented |
|-------------|-------------------------|
| 4+ OpenGL primitives | Points (stars), Lines (moon rays, water ripples), LineLoop (moon ring), Triangles (sky, mountains), TriangleFan (moon, clouds) |
| Line, Circle, Ellipse functions | `Graphics/ShapeRenderer.cs` |
| Vertex colors, Vertex & Fragment shaders | `Shaders/shader.vert`, `Shaders/shader.frag` |
| Translation | Clouds move across the sky |
| Rotation | Moon rays rotate |
| Scaling | Clouds slowly grow and shrink |
| Reflection | Mountains mirrored in the lake (`Mountains.DrawReflection`) |
| Transformation matrices in the vertex shader | `uProjection * uTransform` in `shader.vert` |
| Time-based animation (deltaTime) | `Update(float deltaTime)` in every object |
| 3+ keyboard controls | Space, Up, Down, N |
| 6+ objects, 3 moving at different speeds | Sky, stars, moon, 3 clouds, mountains, lake – the clouds move at different speeds |
| Modular code | One class per object in `Objects/`, plus `Scene`, `Shader`, `ShapeRenderer` |
| 2 original additions | Twinkling stars and smooth day/night transition |

## Project structure

```
AnimatedNightSky/
├── Program.cs              window, input, game loop
├── Scene.cs                owns all objects, pause/speed state
├── DayNightCycle.cs        day/night blending shared by all objects
├── Graphics/
│   ├── Shader.cs           loads and compiles GLSL shaders
│   └── ShapeRenderer.cs    line, circle, ellipse, triangle, point drawing
├── Objects/                Sky, Stars, Moon, Cloud, Mountains, Lake
└── Shaders/                shader.vert, shader.frag
```

## References

- OpenTK documentation: https://opentk.net/learn/
- LearnOpenTK samples: https://github.com/opentk/LearnOpenTK