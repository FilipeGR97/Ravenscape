using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Vertex-coloured material that bends tree crowns in a slow breeze. The bend grows with height and
/// leaves the trunk base still; each tree has its own phase (from where it stands) so a forest does
/// not move in lockstep. The wind blows the same way in the world, whatever each tree's rotation.
/// </summary>
public static class WindMaterial
{
    public const string StrengthParameter = "wind_strength";
    public const float DefaultStrength = 0.05f;

    private const string ShaderCode = """
        shader_type spatial;
        uniform float wind_strength = 0.05;
        uniform float wind_speed = 1.1;
        uniform vec2 wind_direction = vec2(0.8, 0.6);
        uniform float sway_start = 1.0;

        vec3 srgb_to_linear(vec3 c) {
            return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(vec3(0.04045), c));
        }

        void vertex() {
            vec3 origin = MODEL_MATRIX[3].xyz;
            float bend = max(VERTEX.y - sway_start, 0.0);
            bend *= bend;
            float phase = TIME * wind_speed + origin.x * 0.37 + origin.z * 0.23;
            float gust = sin(phase) + 0.35 * sin(phase * 2.3 + 1.7);
            vec3 push = vec3(wind_direction.x, 0.0, wind_direction.y) * gust * wind_strength * bend;
            VERTEX += inverse(mat3(MODEL_MATRIX)) * push;
        }

        void fragment() {
            ALBEDO = srgb_to_linear(COLOR.rgb);
            ROUGHNESS = 0.9;
        }
        """;

    public static ShaderMaterial Create()
    {
        var material = new ShaderMaterial { Shader = new Shader { Code = ShaderCode } };
        material.SetShaderParameter(StrengthParameter, DefaultStrength);
        return material;
    }
}
