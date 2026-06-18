#version 330 core
layout (location = 0) in vec3 aPos;
layout (location = 1) in vec3 aNormal;
layout (location = 2) in vec2 aTexCoords;

uniform mat4 model;
uniform mat4 view;
uniform mat4 projection;

out vec3 frag_pos;
out vec3 frag_normal;
out vec2 frag_texCoords;

void main()
{
	gl_Position = projection * view * model * vec4(aPos, 1.0);
	frag_pos = vec3(model * vec4(aPos, 1.0));
	frag_normal = mat3(transpose(inverse(model))) * aNormal;
	frag_texCoords = aTexCoords;
}