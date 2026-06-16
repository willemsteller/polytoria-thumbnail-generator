#version 330 core
out vec4 FragColor;

in vec3 FragPos;
in vec3 Normal;

uniform vec3 color;
uniform vec3 lightDir;
uniform vec3 viewPos;
uniform vec3 lightColor;

void main()
{
	// ambient
	vec3 ambient = 0.1 * lightColor;
	
	// diffuse
	vec3 norm = normalize(Normal);
	vec3 lightNorm = normalize(-lightDir);
	float diff = max(dot(norm, lightNorm), 0.0);
	vec3 diffuse = diff * lightColor;
	
	// specular
	vec3 viewDir = normalize(viewPos - FragPos);
	vec3 reflectDir = reflect(-lightNorm, norm);
	float spec = pow(max(dot(viewDir, reflectDir), 0.0), 32);
	vec3 specular = spec * lightColor * 0.5;
	
	vec3 result = (ambient + diffuse + specular) * color;
	FragColor = vec4(result, 1.0);
}