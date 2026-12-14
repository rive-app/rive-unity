using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;
using System.Numerics;
using Rive.Producer;
using Rive.Host;
using Rive.Utils;

namespace Rive
{
    internal sealed class RiveCommandBuffer : CommandBuffer
    {
        // Keeps the renderer, and so its queue, alive while the buffer can
        // still replay it.
        private readonly Renderer m_renderer;

        internal RiveCommandBuffer(Renderer renderer)
        {
            m_renderer = renderer;
        }
    }

    internal class CoroutineRunner : MonoBehaviour { }

    /// <summary>
    /// Records draws for a <see cref="RenderQueue"/>. Main thread only.
    /// </summary>
    public sealed class Renderer : IRenderer
    {
        private readonly RenderQueue m_renderQueue;
        // Copies, so a disposed queue's handle and id resolve to nothing
        // rather than to whatever comes next.
        private readonly NativeRenderQueueHandle m_nativeRenderQueue;
        private readonly uint m_renderId;

        // The draw list lives here, not in native, so a frame costs one call.
        private readonly List<DrawOp> m_ops = new List<DrawOp>();
        // One entry per op, null when the op has no artboard. The native
        // pointer is read from here at record time, so a disposed artboard is
        // dropped instead of leaving a dangling pointer in the list.
        private readonly List<Artboard> m_opArtboards = new List<Artboard>();
        private DrawOp[] m_scratch = new DrawOp[64];
        private readonly RecordStaging m_staging = new RecordStaging();
        private bool m_recordsAsynchronously;
        private bool m_artboardDirtCheckEnabled;
        private bool m_forceRenderNext = true;

        // Queues with a renderer added to a command buffer. Unity can replay
        // that buffer every frame without calling back in, so the late step
        // records any that nothing else has since the last one. Weak, so a
        // queue nobody holds still finalizes. Main thread only.
        private static readonly List<WeakReference<RenderQueue>> s_replayedQueues =
            new List<WeakReference<RenderQueue>>();
        // Counts late steps, so a record can tell whether it's this frame's.
        private static int s_lateStep;

        /// Set while a BackgroundThread panel exists. Its frames only show the
        /// frame after they're recorded, so main thread records wait as well,
        /// or a main thread panel's render event would take its frames before
        /// they're due and they'd never show. Main thread only.
        internal static bool DelayMainThreadRecords;
        private int m_recordedAtStep = -1;
        private int m_replayRecordsForTests;

        internal Renderer(RenderQueue queue)
        {
            m_renderQueue = queue;
            m_nativeRenderQueue = queue.NativeHandle;
            m_renderId = queue.RenderId;
        }

        internal RenderQueue RenderQueue => m_renderQueue;

        internal bool RecordsAsynchronously =>
            m_recordsAsynchronously;

        /// Draws with inkbleed from the next frame. Callers check it's supported.
        internal void SetInkbleed(bool enabled)
        {
            if (m_inkbleed != enabled)
            {
                m_inkbleed = enabled;
                m_renderQueue.SetInkbleed(enabled);
            }
        }

        private bool m_inkbleed;

        internal void SetRecordsAsynchronously(bool enabled)
        {
            m_recordsAsynchronously = enabled;
        }

        /// The late step this last recorded in. Tests only.
        internal int RecordedAtStep => m_recordedAtStep;

        /// Tests. Everything recorded so far has reached the server.
        internal void SettleRecordsForTests() => m_staging.SettleForTests();

        internal static int LateStep => s_lateStep;

        /// Records the late step made because nothing else did. Tests only.
        internal int ReplayRecordsForTests => m_replayRecordsForTests;

        internal void InvalidateTarget()
        {
            m_renderQueue.InvalidateTarget();
        }

        /// <summary>
        /// Clear the commands in the render queue.
        /// </summary>
        public void Clear()
        {
            m_ops.Clear();
            m_opArtboards.Clear();
            m_forceRenderNext = true;
        }

        /// <summary>
        /// Enables/disables checking whether any artboards referenced by this render queue have dirt (didChange)
        /// to decide if a render should occur.
        /// This is a render-queue level setting: if any artboard in the queue has dirt, the entire queue can redraw.
        /// </summary>
        internal void SetArtboardDirtCheckEnabled(bool enabled)
        {
            if (m_artboardDirtCheckEnabled != enabled)
            {
                m_artboardDirtCheckEnabled = enabled;
                m_forceRenderNext = true;
            }
        }

        /// <summary>
        /// Draw the given artboard to the render queue.
        /// </summary>
        public void Draw(Artboard artboard)
        {
            if (artboard == null)
            {
                throw new ArgumentException("A non null artboard must be provided.");
            }
            Add(DrawOp.DrawArtboard(default), artboard);
        }

        /// <summary>
        /// Clip the render queue to a rect of the given size, starting at the origin.
        /// </summary>
        public void ClipRect(float width, float height)
        {
            Add(DrawOp.ClipRect(width, height), null);
        }

        /// <summary>
        /// Save the current render queue state.
        /// </summary>
        public void Save()
        {
            Add(DrawOp.Save(), null);
        }

        /// <summary>
        /// Restore the last saved render queue state.
        /// </summary>
        public void Restore()
        {
            Add(DrawOp.Restore(), null);
        }

        /// <summary>
        /// Transform the render queue by the given translation.
        /// </summary>
        public void Translate(System.Numerics.Vector2 translation)
        {
            Add(DrawOp.Translate(translation.X, translation.Y), null);
        }

        /// <summary>
        /// Transform the render queue by the given translation.
        /// </summary>
        public void Translate(float x, float y)
        {
            Add(DrawOp.Translate(x, y), null);
        }

        /// <summary>
        /// Transform the render queue by the given matrix.
        /// </summary>
        public void Transform(System.Numerics.Matrix3x2 matrix)
        {
            Add(DrawOp.Transform(matrix), null);
        }

        /// <summary>
        /// Align the artboard to the given fit and alignment.
        /// </summary>
        public void Align(Fit fit, Alignment alignment, Artboard artboard, float scaleFactor = 1.0f)
        {
            if (artboard == null)
            {
                throw new ArgumentException("A non null artboard must be provided.");
            }
            Add(DrawOp.Align(fit, alignment, default, scaleFactor), artboard);
        }

        /// <summary>
        /// Align the artboard to the given fit and alignment, within the given frame.
        /// </summary>
        public void Align(Fit fit, Alignment alignment, Artboard artboard, AABB frame, float scaleFactor = 1.0f)
        {
            if (artboard == null)
            {
                throw new ArgumentException("A non null artboard must be provided.");
            }
            Add(
                DrawOp.AlignWithFrame(fit, alignment, default, frame, scaleFactor),
                artboard);
        }

        [Obsolete(ObsoleteMessages.PresentingRenderer)]
        public void Submit()
        {
            m_renderQueue.WarnIfNoTarget();
            IssueSubmit();
        }

        private void IssueSubmit()
        {
            var commandBuffer = new RiveCommandBuffer(this);
            if (m_renderQueue.Texture != null)
            {
                commandBuffer.SetRenderTarget(m_renderQueue.Texture);
            }

            m_renderQueue.UpdateDelayedRenderTexture();
            // A one-off submit has no later event to show a held back frame.
            RecordForGpuCanvas(showRightAway: true);

            commandBuffer.IssuePluginEventAndData(
                getRenderCommandBufferCallback(),
                RenderLifetime.EventId,
                RenderLifetime.EventData(m_renderId, RenderLifetime.FrameBound())
            );
            Graphics.ExecuteCommandBuffer(commandBuffer);
        }

        [Obsolete(ObsoleteMessages.PresentingRenderer)]
        public CommandBuffer ToCommandBuffer()
        {
            return ToCommandBuffer(recordNow: true);
        }

        internal CommandBuffer ToCommandBuffer(bool recordNow)
        {
            var commandBuffer = new RiveCommandBuffer(this);
            AddToCommandBuffer(commandBuffer, recordNow);
            return commandBuffer;
        }

        [Obsolete(ObsoleteMessages.PresentingRenderer)]
        public void AddToCommandBuffer(CommandBuffer commandBuffer)
        {
            AddToCommandBuffer(commandBuffer, recordNow: true);
        }

        // How the pipeline handlers present, so it isn't obsolete.
        void IRenderer.AddToCommandBuffer(CommandBuffer commandBuffer)
        {
            AddToCommandBuffer(commandBuffer, recordNow: true);
        }

        /// recordNow false builds the buffer without recording, for a buffer
        /// whose owner records it every frame anyway, like Built-in's. A new
        /// renderer records synchronously until its panel says otherwise, so
        /// recording here could wait on Rive being busy.
        internal void AddToCommandBuffer(CommandBuffer commandBuffer, bool recordNow)
        {
            m_renderQueue.WarnIfNoTarget();
            if (
                UnityEngine.SystemInfo.graphicsDeviceType
                == UnityEngine.Rendering.GraphicsDeviceType.Metal
            )
            {
                // Unity seems to have the wrong texture bound when querying the
                // exposed CurrentRenderPassDescriptor's colorAttachment. This
                // forces the Metal backend to catch up.
                commandBuffer.DrawMesh(
                    GetResetMesh(),
                    new UnityEngine.Matrix4x4(),
                    GetResetMaterial()
                );
            }

            m_renderQueue.UpdateDelayedRenderTexture();
            if (recordNow)
            {
                RecordForGpuCanvas(showRightAway: false);
            }
            TrackReplayed();

            commandBuffer.IssuePluginEventAndData(
                getRenderCommandBufferCallback(),
                RenderLifetime.EventId,
                RenderLifetime.EventData(m_renderId, RenderLifetime.FrameBound())
            );
            commandBuffer.IssuePluginEvent(getInvalidateState(), RenderLifetime.EventId);
        }

#if UNITY_2023_1_OR_NEWER && RIVE_USING_URP

        [Obsolete(ObsoleteMessages.PresentingRenderer)]
        public void AddToCommandBuffer(UnsafeCommandBuffer commandBuffer)
        {
            AddToCommandBuffer(commandBuffer, recordNow: true);
        }

        internal void AddToCommandBuffer(UnsafeCommandBuffer commandBuffer, bool recordNow)
        {
            m_renderQueue.WarnIfNoTarget();
            if (
                UnityEngine.SystemInfo.graphicsDeviceType
                == UnityEngine.Rendering.GraphicsDeviceType.Metal
            )
            {
                commandBuffer.DrawMesh(
                    GetResetMesh(),
                    new UnityEngine.Matrix4x4(),
                    GetResetMaterial()
                );
            }

            m_renderQueue.UpdateDelayedRenderTexture();
            if (recordNow)
            {
                RecordForGpuCanvas(showRightAway: false);
            }
            TrackReplayed();

            commandBuffer.IssuePluginEventAndData(
                getRenderCommandBufferCallback(),
                RenderLifetime.EventId,
                RenderLifetime.EventData(m_renderId, RenderLifetime.FrameBound())
            );
            commandBuffer.IssuePluginEvent(getInvalidateState(), RenderLifetime.EventId);
        }

#endif

        /// <summary>
        /// Hands this frame's draw list to the server, which records it into
        /// the deferred session so the render thread only has to replay it.
        ///
        /// Has to run once per frame the queue is going to be drawn. Submit and
        /// AddToCommandBuffer cover the callers that re-issue every frame; a caller
        /// that registers a command buffer once and lets it replay, like the
        /// built-in render pipeline handler, calls this itself.
        /// </summary>
        private void Add(DrawOp op, Artboard artboard)
        {
            m_ops.Add(op);
            m_opArtboards.Add(artboard);
        }

        /// For a buffer built earlier, like a camera's, which replays with the
        /// bound it was built with. The frame loop and Built-in record this way.
        internal void RecordForGpuCanvas()
        {
            RecordForGpuCanvas(showRightAway: false, forEarlierBuffer: true);
        }

        /// showRightAway tags the record 0, which any render event may replay.
        /// Otherwise it waits for the frame after this one. forEarlierBuffer
        /// tells the render event to use this record's bound, not its own.
        internal void RecordForGpuCanvas(bool showRightAway, bool forEarlierBuffer = false)
        {
            m_renderQueue.CheckTextureStillThere();
            m_recordedAtStep = s_lateStep;
            CanvasNative.SetFrameBound(m_renderId, RenderLifetime.FrameBound(), forEarlierBuffer);
            int count = m_ops.Count;
            if (!m_recordsAsynchronously)
            {
                if (count > m_scratch.Length)
                {
                    m_scratch = new DrawOp[Mathf.NextPowerOfTwo(count)];
                }
                CopyDrawOps(m_scratch, count);
                RecordStaging.Record synchronous = m_staging.Synchronous;
                synchronous.Ops = m_scratch;
                synchronous.Count = count;
                synchronous.Queue = m_nativeRenderQueue;
                synchronous.Generation = m_renderQueue.Generation;
                synchronous.DirtCheckEnabled = m_artboardDirtCheckEnabled;
                synchronous.ForceRenderNext = m_forceRenderNext;
                // Recorded before its event runs, so there's nothing to wait
                // for, unless background panels' frames are waiting too.
                synchronous.Frame = DelayMainThreadRecords ? (uint)Time.frameCount : 0u;
                m_staging.SendAndWait();
                m_forceRenderNext = false;
                return;
            }

            RecordStaging.Record record = m_staging.Begin();
            if (record.Ops == null || record.Ops.Length < count)
            {
                record.Ops = new DrawOp[Mathf.NextPowerOfTwo(Mathf.Max(1, count))];
            }
            CopyDrawOps(record.Ops, count);
            record.Count = count;
            record.Queue = m_nativeRenderQueue;
            record.Generation = m_renderQueue.Generation;
            record.DirtCheckEnabled = m_artboardDirtCheckEnabled;
            // A record still waiting may carry a force the server hasn't seen.
            record.ForceRenderNext |= m_forceRenderNext;
            record.Frame = showRightAway ? 0u : (uint)Time.frameCount;
            // A one-off submit has nothing after it to take its place.
            record.Replaceable = !showRightAway;
            m_forceRenderNext = false;
            m_staging.Send(record);
        }

        private void CopyDrawOps(DrawOp[] destination, int count)
        {
            m_ops.CopyTo(destination);

            // Read the handles now rather than when the op was added. The
            // list is replayed every camera render and a widget can be
            // unloaded in between; a handle for an artboard that has gone
            // resolves to nothing natively, so nothing here has to guess.
            for (int i = 0; i < count; i++)
            {
                Artboard artboard = m_opArtboards[i];
                destination[i].Artboard =
                    artboard != null ? artboard.NativeArtboard : default;
            }
        }

        // Play mode only, where the late step runs. The editor's previews
        // record on every repaint anyway.
        private void TrackReplayed()
        {
            if (ReferenceEquals(m_renderQueue.ReplayedRenderer, this) ||
                !CommandTransport.IsMainThread || !Application.isPlaying)
            {
                return;
            }
            // The queue keeps it, since the buffer may be all that's left of
            // it, as with queue.Renderer().AddToCommandBuffer(buffer).
            if (m_renderQueue.KeepReplayed(this))
            {
                s_replayedQueues.Add(new WeakReference<RenderQueue>(m_renderQueue));
            }
            RiveFrameLoop.Ensure();
        }

        /// The frame loop's late step, after the components have recorded.
        /// Records each replayed renderer nothing has recorded since the last
        /// one. URP and HDRP record while rendering, after this step, which
        /// counts for the next one, so they're never recorded twice.
        internal static void RecordReplayed()
        {
            for (int i = s_replayedQueues.Count - 1; i >= 0; i--)
            {
                if (!s_replayedQueues[i].TryGetTarget(out RenderQueue queue) ||
                    queue.IsDisposed)
                {
                    s_replayedQueues[i] = s_replayedQueues[s_replayedQueues.Count - 1];
                    s_replayedQueues.RemoveAt(s_replayedQueues.Count - 1);
                    continue;
                }
                Renderer renderer = queue.ReplayedRenderer;
                if (renderer == null || renderer.m_recordedAtStep == s_lateStep)
                {
                    continue;
                }
                renderer.m_replayRecordsForTests++;
                try
                {
                    renderer.RecordForGpuCanvas();
                }
                catch (Exception e)
                {
                    DebugLogger.Instance.LogException(e);
                }
            }
            s_lateStep++;
        }

        private static Material m_resetMaterial;
        private static Mesh m_resetMesh;

        private static Material GetResetMaterial()
        {
            if (m_resetMaterial == null)
            {
                m_resetMaterial = new Material(UnityEngine.Shader.Find("UI/Default"));
            }
            return m_resetMaterial;
        }

        private static Mesh GetResetMesh()
        {
            if (m_resetMesh == null)
            {
                m_resetMesh = new Mesh();
            }
            return m_resetMesh;
        }

        #region Native Methods
        [DllImport(NativeLibrary.name)]
        internal static extern IntPtr getRenderCommandBufferCallback();

        [DllImport(NativeLibrary.name)]
        internal static extern IntPtr getInvalidateState();

        #endregion
    }


    public class RenderQueue : IDisposable
    {
        private bool m_disposed = false;
        private uint m_generation = 1;

        // When using Vulkan we need to pass the RenderTexture.colorBuffer's
        // native pointer. This colorBuffer's native pointer sometimes returns 0
        // (null) even after calling RenderTexture.Create. In these rare cases
        // we hold onto it to try to re-acquire it prior to the next submission.
        private bool m_delayed = false;

        // Set once CheckTextureStillThere told native the texture is gone.
        private bool m_textureGone = false;

        public RenderTexture Texture { get; private set; }

        internal uint Generation => m_generation;

        // Same texture, new layout, so replays drop frames for the old one.
        internal void InvalidateTarget()
        {
            AdvanceGeneration();
            CanvasNative.HandOverGeneration(m_renderId, m_generation);
        }

        internal void AdvanceGeneration()
        {
            m_generation++;
            CanvasNative.SetRenderQueueGeneration(m_nativeRenderQueue, m_generation);
        }

        /// For server calls. Stale once disposed.
        internal NativeRenderQueueHandle NativeHandle => m_nativeRenderQueue;

        internal bool IsDisposed => m_disposed;

        // The renderer most recently added to a command buffer, held for as
        // long as the queue is. Each record replaces the frame the queue
        // shows, so an older one would only be wasted work. See
        // Renderer.RecordReplayed.
        private Renderer m_replayedRenderer;
        private bool m_inReplayList;

        internal Renderer ReplayedRenderer => m_replayedRenderer;

        /// True the first time, when the queue needs adding to the list.
        internal bool KeepReplayed(Renderer renderer)
        {
            m_replayedRenderer = renderer;
            bool first = !m_inReplayList;
            m_inReplayList = true;
            return first;
        }

        /// What render events carry. 0 once disposed.
        internal uint RenderId => m_renderId;


        private void Initialize(RenderTexture texture, bool clear)
        {
            m_updateDelayedCallback = UpdateDelayedRenderTexture;

            Texture = texture;
            ValidateRenderTexture(texture, true);
            NativeUsageGuard.ThrowIfNativeUnavailable();
            if (texture != null)
            {
                texture.Create();
            }
            IntPtr pointer = texture == null ? IntPtr.Zero : GetNativeTexturePointer(texture);
            uint width = (uint)(texture?.width ?? 0);
            uint height = (uint)(texture?.height ?? 0);
            NativeLoadFailureReason? failure = null;
            uint renderId = 0;
            try
            {
                m_nativeRenderQueue = CanvasNative.MakeRenderQueue(pointer, width, height, clear, out renderId);
            }
            catch (DllNotFoundException)
            {
                failure = NativeLoadFailureReason.LibraryNotFound;
            }
            catch (EntryPointNotFoundException)
            {
                failure = NativeLoadFailureReason.EntryPointMissing;
            }
            m_renderId = renderId;
            if (failure.HasValue)
            {
                NativeUsageGuard.MarkNativeLoadFailed(failure.Value);
            }
            // Anything a finalizer retired off the main thread goes out now.
            RenderLifetime.Flush();
        }

        /// <summary>
        /// Creates a render queue that draws into <paramref name="texture"/>.
        /// </summary>
        /// <param name="texture">The texture to draw into. Drawing without one is deprecated, so pass it here or call <see cref="UpdateTexture"/> before drawing.</param>
        /// <param name="clear">Whether each frame clears the texture first.</param>
        public RenderQueue(RenderTexture texture = null, bool clear = true)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            m_warnWithoutTarget = true;
#endif
            Initialize(texture, clear);
        }

        internal RenderQueue(RenderTexture texture, bool clear, MonoBehaviour coroutineHelper)
        {
            CoroutineHelper = coroutineHelper;
            Initialize(texture, clear);
        }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
        // Made through the public constructor. Our own queues can draw
        // without a target, like the Metal asset thumbnail.
        private readonly bool m_warnWithoutTarget;
        private static bool s_warnedWithoutTarget;

        /// Tests. Lets the next draw without a target warn again.
        internal static void ResetWarningForTests()
        {
            s_warnedWithoutTarget = false;
        }
#endif

        /// Main thread, as a renderer draws. Development builds only.
        internal void WarnIfNoTarget()
        {
            ThreadCheck.Main();
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            // Dispose drops the texture, and drawing on a disposed queue does nothing.
            if (Texture != null || IsDisposed || !m_warnWithoutTarget || s_warnedWithoutTarget)
            {
                return;
            }
            s_warnedWithoutTarget = true;
            DebugLogger.Instance.LogWarning(ObsoleteMessages.DrawingWithoutTarget + " Logged once, in development builds only.");
#endif
        }

        public Renderer Renderer()
        {
            if (!m_nativeRenderQueue.IsValid)
            {
                return null;
            }
            return new Renderer(this);
        }

        ~RenderQueue()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!m_disposed)
            {
                if (m_nativeRenderQueue.IsValid)
                {
                    // The server lets go first, then the retire event runs
                    // behind every render event already queued. The queue is
                    // freed by whichever lands last.
                    CanvasNative.UnrefRenderQueue(m_nativeRenderQueue);
                    RenderLifetime.Retire(getRetireRenderQueueCallback(), m_renderId);
                    m_nativeRenderQueue = default;
                    m_renderId = 0;

                    // This drops the queue's references to the artboards it
                    // drew, which is what finally releases their file and
                    // queues its GPU resources for destruction. Nothing may be
                    // left to render a frame that would carry them.
                    GpuCanvasResources.RequestFlush();
                }

                Texture = null;
                m_replayedRenderer = null;
                m_disposed = true;
            }
        }

        static void ValidateRenderTexture(RenderTexture texture, bool allowNull = false)
        {
            if (allowNull && texture == null)
            {
                return;
            }
            if (texture == null)
            {
                throw new ArgumentException("A non null RenderTexture must be provided.");
            }
            if (
                UnityEngine.SystemInfo.graphicsDeviceType
                    == UnityEngine.Rendering.GraphicsDeviceType.Direct3D11
                && !texture.enableRandomWrite
            )
            {
                throw new ArgumentException(
                    "RenderTexture must have enableRandomWrite set to true for D3D11."
                );
            }
        }


        static WaitForEndOfFrame s_waitForEndOfFrame = new WaitForEndOfFrame();
        private CallbackEventHandler m_updateDelayedCallback;

        private static MonoBehaviour s_coroutineHelper;

        /// <summary>
        /// Used to run coroutines for the render queue. Needs to be a dontdestroyonload object so that it can be used across scenes.
        /// </summary>
        internal MonoBehaviour CoroutineHelper { get { return s_coroutineHelper; } set { s_coroutineHelper = value; } }

        private delegate void CallbackEventHandler();
        private static IEnumerator CallCallback(CallbackEventHandler callback)
        {
            yield return s_waitForEndOfFrame;
            callback();
        }

        private static void EndOfFrame(CallbackEventHandler callback)
        {
            if (Application.isPlaying)
            {
                if (s_coroutineHelper == null)
                {
                    s_coroutineHelper = new GameObject("[Rive] RenderQueue Coroutine Helper").AddComponent<CoroutineRunner>();
                    UnityEngine.Object.DontDestroyOnLoad(s_coroutineHelper.gameObject);
                }
                s_coroutineHelper.StartCoroutine(CallCallback(callback));
            }
        }

        private IntPtr GetNativeTexturePointer(RenderTexture texture)
        {
            if (UnityEngine.SystemInfo.graphicsDeviceType
                    == UnityEngine.Rendering.GraphicsDeviceType.Vulkan)
            {
                IntPtr pointer = texture.colorBuffer.GetNativeRenderBufferPtr();
                if (pointer == IntPtr.Zero)
                {
                    texture.Create();
                    pointer = texture.colorBuffer.GetNativeRenderBufferPtr();
                    if (pointer == IntPtr.Zero)
                    {
                        m_delayed = true;
                        EndOfFrame(m_updateDelayedCallback);
                    }
                }
                return pointer;
            }
            return texture.GetNativeTexturePtr();
        }

        internal void SetInkbleed(bool enabled)
        {
            CanvasNative.SetRenderQueueInkbleed(m_nativeRenderQueue, enabled);
        }

        internal void UpdateDelayedRenderTexture()
        {
            if (!m_delayed || Texture == null)
            {
                return;
            }
            IntPtr pointer = GetNativeTexturePointer(Texture);
            if (pointer == IntPtr.Zero)
            {
                // Unity still hasn't made it, which graphics jobs make likelier.
                // GetNativeTexturePointer queued another try, and native already
                // has no texture, so there's nothing to send yet.
                return;
            }
            AdvanceGeneration();
            CanvasNative.UpdateRenderTexture(
                m_nativeRenderQueue,
                m_renderId,
                pointer,
                (uint)Texture.width,
                (uint)Texture.height,
                m_generation
            );
            m_delayed = false;
        }

        // Main thread, before each record, so the replays after it never draw
        // into a texture destroyed or released while we still use it. It
        // comes back if the texture is created again.
        internal void CheckTextureStillThere()
        {
            ThreadCheck.Main();
            if (ReferenceEquals(Texture, null) || m_delayed)
            {
                return;
            }
            bool gone = Texture == null || !Texture.IsCreated();
            if (gone == m_textureGone)
            {
                return;
            }
            if (gone)
            {
                m_textureGone = true;
                CanvasNative.TextureGone(m_renderId, m_generation);
            }
            else
            {
                UpdateTexture(Texture);
            }
        }

        /// <summary>
        /// Update the render queue's target texture.
        /// </summary>
        public void UpdateTexture(RenderTexture texture)
        {
            m_textureGone = false;
            ValidateRenderTexture(texture);
            IntPtr pointer = GetNativeTexturePointer(texture);
            AdvanceGeneration();
            CanvasNative.UpdateRenderTexture(
                m_nativeRenderQueue,
                m_renderId,
                pointer,
                (uint)texture.width,
                (uint)texture.height,
                m_generation
            );
            Texture = texture;
        }

        private NativeRenderQueueHandle m_nativeRenderQueue;
        private uint m_renderId;


        #region Native Methods
        [DllImport(NativeLibrary.name)]
        private static extern IntPtr getRetireRenderQueueCallback();

        /// Tests. Whether server calls and render events can still reach it.
        internal static void RiveGetRenderQueueLiveness(
            NativeRenderQueueHandle renderQueue,
            uint renderId,
            out bool handleLive,
            out bool renderLive)
        {
            CanvasNative.GetRenderQueueLiveness(renderQueue, renderId, out handleLive, out renderLive);
        }

        [DllImport(NativeLibrary.name)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool supportsDrawingToScreen();

        [Obsolete(ObsoleteMessages.DrawingWithoutTarget)]
        public static bool SupportsDrawingToScreen()
        {
            return supportsDrawingToScreen();
        }
        #endregion
    }
}
