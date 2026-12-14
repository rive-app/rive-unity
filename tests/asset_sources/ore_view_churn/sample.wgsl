@group(0) @binding(0) var tex: texture_2d<f32>;
@group(0) @binding(1) var samp: sampler;

struct VOut {
    @builtin(position) pos: vec4f,
    @location(0) uv: vec2f,
};

@vertex
fn vs(@builtin(vertex_index) i: u32) -> VOut {
    var corners = array<vec2f, 3>(vec2f(-1.0, -1.0), vec2f(3.0, -1.0), vec2f(-1.0, 3.0));
    let p = corners[i];
    var o: VOut;
    o.pos = vec4f(p, 0.0, 1.0);
    o.uv = p * 0.5 + vec2f(0.5, 0.5);
    return o;
}

@fragment
fn fs(v: VOut) -> @location(0) vec4f {
    return textureSample(tex, samp, v.uv);
}
