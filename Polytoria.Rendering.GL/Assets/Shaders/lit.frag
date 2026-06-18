#version 330 core

struct Material
{
	sampler2D albedoMap;
	int useAlbedoTexture;
	vec4 baseColor;
	vec3 specular;
	float shininess;
	float alphaCutoff;
};

struct Light {
	vec3 direction;
	vec3 diffuse;
	vec3 specular;
};

uniform Material material;
uniform Light light;

uniform vec3 ambientColor;
uniform vec3 viewPos;

in vec3 frag_pos;
in vec2 frag_texCoords;
in vec3 frag_normal;

out vec4 out_color;

void main()
{
	vec4 baseColor = material.baseColor;
	if (material.useAlbedoTexture == 1)
	{
		baseColor *= texture(material.albedoMap, frag_texCoords);
	}

	if (baseColor.a < material.alphaCutoff)
	{
		discard;
	}

	vec3 albedo = baseColor.rgb;
	vec3 ambient = ambientColor * albedo;

	vec3 norm = normalize(frag_normal);
	vec3 lightDir = normalize(-light.direction);
	float diff = max(dot(norm, lightDir), 0.0);
	vec3 diffuse = albedo * diff * light.diffuse;

	vec3 viewDir = normalize(viewPos - frag_pos);
	vec3 reflectDir = reflect(-lightDir, norm);
	float spec = pow(max(dot(viewDir, reflectDir), 0.0), material.shininess);
	vec3 specular = light.specular * (spec * material.specular);

	vec3 result = ambient + diffuse + specular;
	out_color = vec4(result, baseColor.a);
}
