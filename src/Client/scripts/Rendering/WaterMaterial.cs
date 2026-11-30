using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Stylised water: light and clear by the banks, darker in the middle, with slow drifting ripples
/// and a band of foam along the shore that breathes in and out. The distance to the bank comes in
/// the vertex colour's red channel (see <see cref="WaterBuilder"/>), so no texture is needed.
/// </summary>
public static class WaterMaterial
{
    private const string ShaderCode = """
        shader_type spatial;
        render_mode blend_mix, depth_draw_opaque, cull_back, diffuse_burley;

        uniform vec3 shallow_color : source_color = vec3(0.33, 0.64, 0.62);
        uniform vec3 deep_color : source_color = vec3(0.11, 0.33, 0.42);
        uniform vec3 foam_color : source_color = vec3(0.93, 0.96, 0.93);
        uniform float max_distance = 4.0;
        uniform float deep_at = 3.0;
        // The bank slopes under the surface for the first quarter tile, so the band must reach past it.
        uniform float foam_width = 0.62;

        varying vec3 world_pos;

        float hash(vec2 p) {
            p = fract(p * vec2(0.1031, 0.1030));
            p += dot(p, p.yx + 33.33);
            return fract((p.x + p.y) * p.x);
        }

        float noise(vec2 p) {
            vec2 i = floor(p);
            vec2 f = fract(p);
            vec2 u = f * f * (3.0 - 2.0 * f);
            return mix(mix(hash(i), hash(i + vec2(1.0, 0.0)), u.x),
                       mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), u.x), u.y);
        }

        void vertex() {
            world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
            VERTEX.y += sin(TIME * 1.1 + world_pos.x * 0.7 + world_pos.z * 0.5) * 0.012;
        }

        void fragment() {
            vec2 p = world_pos.xz;
            float dist = COLOR.r * max_distance;
            float depth = clamp(dist / deep_at, 0.0, 1.0);
            vec2 drift = vec2(TIME * 0.06, TIME * 0.035);

            float ripple = noise(p * 1.3 + drift) * 0.6 + noise(p * 3.2 - drift * 1.7) * 0.4;
            vec3 water = mix(shallow_color, deep_color, depth) * (0.9 + 0.2 * ripple);

            float edge = foam_width * (0.75 + 0.25 * sin(TIME * 1.3 + (p.x + p.y) * 0.9))
                + (noise(p * 2.2 + drift * 3.0) - 0.5) * 0.3;
            float band = 1.0 - smoothstep(edge - 0.12, edge, dist);
            float bubbles = smoothstep(0.35, 0.55, noise(p * 7.0 + drift * 5.0));
            float outer = (1.0 - smoothstep(0.0, 0.06, abs(dist - edge - 0.35))) * 0.25 * bubbles;
            float foam = max(band * mix(0.55, 1.0, bubbles), outer);

            ALBEDO = mix(water, foam_color, foam);
            ALPHA = mix(mix(0.62, 0.88, depth), 0.95, foam);
            ROUGHNESS = mix(0.12, 0.85, foam);
            SPECULAR = 0.45;
        }
        """;

    public static ShaderMaterial Create(float maxDistance)
    {
        var material = new ShaderMaterial { Shader = new Shader { Code = ShaderCode } };
        material.SetShaderParameter("max_distance", maxDistance);
        return material;
    }
}
