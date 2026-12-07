#version 330 core

layout(location = 0) in vec2 aPosition;
layout(location = 1) in vec3 aColor;

out vec3 vColor;

uniform mat4 uTransform;   // model transform: translate, rotate, scale, reflect
uniform mat4 uProjection;  // keeps the aspect ratio correct

void main()
{
    gl_Position = uProjection * uTransform * vec4(aPosition, 0.0, 1.0);
    vColor = aColor;
}