-- Test asset. Every frame makes a new 1x1 orange texture, view and bind group
-- and draws it over a blue clear, so a backend that runs out of view slots
-- shows blue. It also makes a depth texture and view every frame, and the
-- old ones wait on Luau's GC, so many are alive at once.

type Churn = {
    context: Context?,
    canvas: GPUCanvas?,
    pipeline: GPUPipeline?,
    sampler: GPUSampler?,
    imageSampler: ImageSampler,
    pixel: buffer,
}

function init(self: Churn, context: Context): boolean
    self.context = context
    self.canvas = context:gpuCanvas()
    local shader = context:shader('sample')
    if shader ~= nil and self.canvas ~= nil then
        self.pipeline = GPUPipeline.new({
            vertex = { module = shader, entryPoint = 'vs' },
            fragment = { module = shader, entryPoint = 'fs' },
            vertexLayout = {},
            colorTargets = { { format = self.canvas.format } },
        })
    end
    self.sampler = GPUSampler.new({ min = 'nearest', mag = 'nearest', mipmap = 'nearest' })
    buffer.writeu8(self.pixel, 0, 255)
    buffer.writeu8(self.pixel, 1, 140)
    buffer.writeu8(self.pixel, 2, 0)
    buffer.writeu8(self.pixel, 3, 255)
    return true
end

function resize(self: Churn, size: Vector, scale: number)
    local canvas = self.canvas
    if canvas ~= nil and size.x > 0 and size.y > 0 then
        canvas:resize(size.x, size.y)
    end
end

function advance(self: Churn, seconds: number): boolean
    return true
end

function draw(self: Churn, renderer: Renderer)
    local canvas = self.canvas
    local pipeline = self.pipeline
    local sampler = self.sampler
    if canvas == nil or pipeline == nil or sampler == nil or canvas.width <= 0 then
        return
    end
    -- New every frame on purpose, unlike real content.
    local texture = GPUTexture.new({ width = 1, height = 1 })
    texture:upload({ data = self.pixel })
    local bindGroup = GPUBindGroup.new({
        layout = pipeline:getBindGroupLayout(0),
        textures = { { slot = 0, view = texture:view() } },
        samplers = { { slot = 1, sampler = sampler } },
    })
    local pass = canvas:beginRenderPass({
        color = { { loadOp = 'clear', storeOp = 'store', clearColor = { 0, 0, 1, 1 } } },
    })
    pass:setPipeline(pipeline)
    pass:setBindGroup(0, bindGroup)
    pass:draw(3)
    pass:finish()
    -- No draws, so no pipeline has to agree with the depth attachment.
    local depth = GPUTexture.new({
        width = canvas.width,
        height = canvas.height,
        format = 'depth32float',
        renderTarget = true,
    })
    local depthPass = canvas:beginRenderPass({
        color = { { loadOp = 'load', storeOp = 'store' } },
        depthStencil = {
            view = depth:view(),
            depthLoadOp = 'clear',
            depthStoreOp = 'discard',
            depthClearValue = 1,
        },
    })
    depthPass:finish()
    local image = canvas.image
    if image ~= nil then
        renderer:drawImage(image, self.imageSampler, 'srcOver', 1)
    end
end

return function(context: Context): Layout<Churn>
    return {
        context = nil,
        canvas = nil,
        pipeline = nil,
        sampler = nil,
        imageSampler = ImageSampler('clamp', 'clamp', 'nearest'),
        pixel = buffer.create(4),
        init = init,
        resize = resize,
        advance = advance,
        draw = draw,
    }
end
