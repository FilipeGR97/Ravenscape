using Godot;

namespace Ravenscape.Client.Rendering;

/// <summary>
/// Ground material that paints detail into the vertex colours with procedural patterns, so the
/// ground reads at close range without image textures (ADR 0005): soft patches and tufts on natural
/// ground, pebbles on paths, cobbles with dark joints on paving, planks on wooden floors. The
/// pattern comes from UV.x (see <see cref="GroundPattern"/>). Patterns follow world position, so
/// they run on seamlessly across tiles and chunks.
/// </summary>
public static class TerrainMaterial
{
    private const string ShaderCode = """
        shader_type spatial;
        render_mode diffuse_burley;

        uniform float detail_near = 14.0;
        uniform float detail_far = 34.0;
        varying vec3 world_pos;

        vec3 srgb_to_linear(vec3 c) {
            return mix(c / 12.92, pow((c + 0.055) / 1.055, vec3(2.4)), step(vec3(0.04045), c));
        }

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

        // Soft painted patches: large and medium blotches, never a visible grid.
        float patches(vec2 p) {
            return (noise(p * 0.35) - 0.5) * 0.16 + (noise(p * 1.7) - 0.5) * 0.08;
        }

        // Small organic flecks (thresholded noise, not grid cells, which read as pixels).
        float flecks(vec2 p, float scale, float threshold) {
            return smoothstep(threshold, threshold + 0.08, noise(p * scale + 11.0));
        }

        float natural(vec2 p) {
            float tufts = flecks(p, 6.5, 0.70) * -0.08 + flecks(p * 1.3, 5.0, 0.76) * 0.05;
            return 1.0 + patches(p) + tufts;
        }

        float path(vec2 p) {
            float speck = flecks(p, 11.0, 0.74) * 0.10 - flecks(p * 1.7, 9.0, 0.76) * 0.09;
            return 1.0 + patches(p) * 0.8 + speck;
        }

        // Cobbles: jittered cells; the gap between the nearest two centres is the mortar joint.
        float cobbles(vec2 p) {
            vec2 q = p * 2.4;
            vec2 cell = floor(q);
            vec2 f = fract(q);
            float d1 = 8.0;
            float d2 = 8.0;
            vec2 nearest = cell;
            for (int y = -1; y <= 1; y++) {
                for (int x = -1; x <= 1; x++) {
                    vec2 n = vec2(float(x), float(y));
                    vec2 centre = n + 0.2 + 0.6 * vec2(hash(cell + n), hash(cell + n + 17.0));
                    float d = length(centre - f);
                    if (d < d1) { d2 = d1; d1 = d; nearest = cell + n; }
                    else if (d < d2) { d2 = d; }
                }
            }
            // Soft on purpose (owner, 2026-11-30): light joints and gentle tint, so a plaza reads calm.
            float joint = smoothstep(0.02, 0.11, d2 - d1);
            float tint = 0.91 + 0.13 * hash(nearest + 5.0);
            // Rounded tops: each stone is a little brighter in the middle than at its rim.
            float dome = 1.0 - 0.07 * smoothstep(0.15, 0.55, d1);
            return mix(0.82, tint * dome, joint) + patches(p) * 0.6;
        }

        // Planks run along X, 25 cm wide, with staggered butt joints.
        float planks(vec2 p) {
            float row = floor(p.y * 4.0);
            float across = fract(p.y * 4.0);
            float seam = smoothstep(0.0, 0.07, across) * smoothstep(0.0, 0.07, 1.0 - across);
            float along = fract((p.x + hash(vec2(row, 3.0)) * 1.8) / 1.8);
            float butt = smoothstep(0.0, 0.02, along) * smoothstep(0.0, 0.02, 1.0 - along);
            float grain = (noise(vec2(p.x * 1.5, p.y * 40.0)) - 0.5) * 0.10;
            float tint = 0.88 + 0.22 * hash(vec2(row, floor((p.x + hash(vec2(row, 3.0)) * 1.8) / 1.8)));
            return mix(0.55, tint + grain, seam * butt);
        }

        void vertex() {
            world_pos = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
        }

        void fragment() {
            vec2 p = world_pos.xz;
            int pattern = int(UV.x + 0.5);
            float shade = pattern == 1 ? path(p)
                : pattern == 2 ? cobbles(p)
                : pattern == 3 ? planks(p)
                : natural(p);
            // Fine detail fades into the soft patches far away, where it would only shimmer and look busy.
            float far = smoothstep(detail_near, detail_far, distance(world_pos, CAMERA_POSITION_WORLD));
            shade = mix(shade, 1.0 + patches(p) * 0.7, far * 0.8);
            ALBEDO = srgb_to_linear(clamp(COLOR.rgb * shade, 0.0, 1.0));
            ROUGHNESS = 0.95;
            SPECULAR = 0.15;
        }
        """;

    public static ShaderMaterial Create() => new() { Shader = new Shader { Code = ShaderCode } };
}
