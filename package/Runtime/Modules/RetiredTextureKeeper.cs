#if RIVE_USING_EXPERIMENTAL
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Rive.Producer;
using UnityEngine;
using UnityEngine.Rendering;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace Rive
{
    /// <summary>
    /// Keeps intermediates that were still in use when the image queue shut
    /// down, and frees each one once Rive is done with it. It's a hidden
    /// object so the list survives a domain reload.
    /// </summary>
    internal sealed class RetiredTextureKeeper : ScriptableObject
    {
        [SerializeField] private List<RenderTexture> m_textures = new List<RenderTexture>();
        [SerializeField] private List<uint> m_tickets = new List<uint>();

        private static RetiredTextureKeeper s_instance;
        private static bool s_hooked;
        private static int s_lastDrainFrame = -1;
        private static CommandBuffer s_drainBuffer;

        /// Tests only. How many textures are still waiting.
        internal static int CountForTests => Find()?.m_textures.Count ?? 0;

        /// Tests only. Stops freeing anything until a domain reload.
        internal static bool PausedForTests;

        /// Tests only. Keeps a texture under a ticket that never ends, so the
        /// keeper drains every frame until ForgetForTests gets the ticket.
        internal static uint KeepForeverForTests(RenderTexture texture)
        {
            uint ticket = riveRenderImageNextTicket();
            Keep(texture, ticket);
            return ticket;
        }

        /// Tests only. Frees the one texture kept under ticket, without waiting.
        internal static void ForgetForTests(uint ticket)
        {
            RetiredTextureKeeper keeper = Find();
            int index = keeper != null ? keeper.m_tickets.IndexOf(ticket) : -1;
            if (index < 0)
            {
                return;
            }
            ForgetTicket(ticket);
            Free(keeper.m_textures[index]);
            keeper.m_textures.RemoveAt(index);
            keeper.m_tickets.RemoveAt(index);
        }

        /// Main thread. Holds on to texture until native says ticket is done.
        internal static void Keep(RenderTexture texture, uint ticket)
        {
            if (texture == null)
            {
                // Already destroyed, nothing to wait for.
                ForgetTicket(ticket);
                return;
            }
            // Nothing else references it, so we stop Unity unloading it.
            texture.hideFlags |= HideFlags.DontUnloadUnusedAsset;
            RetiredTextureKeeper keeper = Find();
            if (keeper == null)
            {
                keeper = CreateInstance<RetiredTextureKeeper>();
                keeper.hideFlags = HideFlags.HideAndDontSave;
                s_instance = keeper;
            }
            keeper.m_textures.Add(texture);
            keeper.m_tickets.Add(ticket);
            Hook();
        }

        /// Main thread. Works in edit mode too.
        internal static void Free(RenderTexture texture)
        {
            if (texture == null)
            {
                return;
            }
            texture.Release();
            if (Application.isPlaying)
            {
                Destroy(texture);
            }
            else
            {
                DestroyImmediate(texture);
            }
        }

        private static RetiredTextureKeeper Find()
        {
            if (s_instance == null)
            {
                // A domain reload drops our reference but not the object.
                RetiredTextureKeeper[] found = Resources.FindObjectsOfTypeAll<RetiredTextureKeeper>();
                s_instance = found.Length > 0 ? found[0] : null;
            }
            return s_instance;
        }

        private static void Hook()
        {
            if (s_hooked)
            {
                return;
            }
            s_hooked = true;
            Application.onBeforeRender += Tick;
#if UNITY_EDITOR
            EditorApplication.update += Tick;
#endif
        }

        private static void Unhook()
        {
            s_hooked = false;
            Application.onBeforeRender -= Tick;
#if UNITY_EDITOR
            EditorApplication.update -= Tick;
#endif
        }

#if UNITY_EDITOR
        // Hooks back up after a domain reload if anything is still waiting.
        [InitializeOnLoadMethod]
        private static void OnEditorDomainLoad()
        {
            RetiredTextureKeeper keeper = Find();
            if (keeper != null && keeper.m_textures.Count > 0)
            {
                Hook();
            }
        }
#endif

        private static void Tick()
        {
            if (PausedForTests)
            {
                return;
            }
            RetiredTextureKeeper keeper = Find();
            if (keeper == null || keeper.m_textures.Count == 0)
            {
                Unhook();
                if (keeper != null)
                {
                    DestroyImmediate(keeper);
                    s_instance = null;
                }
                return;
            }

            try
            {
                for (int i = keeper.m_textures.Count - 1; i >= 0; i--)
                {
                    RenderTexture texture = keeper.m_textures[i];
                    uint ticket = keeper.m_tickets[i];
                    if (texture == null)
                    {
                        // Destroyed somewhere else.
                        ForgetTicket(ticket);
                    }
                    else if (riveRenderImageReleased(ticket))
                    {
                        Free(texture);
                    }
                    else
                    {
                        continue;
                    }
                    keeper.m_textures.RemoveAt(i);
                    keeper.m_tickets.RemoveAt(i);
                }

                // Nothing may be rendering any more, so we kick the render
                // thread to let go of what it's holding.
                // Once a frame in play mode, since both hooks run there. Every
                // tick in edit mode, where the frame count may not move.
                bool playing = Application.isPlaying;
                if (keeper.m_textures.Count > 0 && (!playing || s_lastDrainFrame != Time.frameCount))
                {
                    s_lastDrainFrame = playing ? Time.frameCount : -1;
                    // Edit mode ticks too often to retire canvas frames. Panels
                    // that went away leave theirs to the flush instead.
                    IssueDrain(retireCanvasFrames: playing);
                }
            }
            catch (DllNotFoundException)
            {
                // No native plugin, so nothing can be using them.
                Unhook();
            }
            catch (EntryPointNotFoundException)
            {
                Unhook();
            }
        }

        private static void IssueDrain(bool retireCanvasFrames)
        {
            if (s_drainBuffer == null)
            {
                s_drainBuffer = new CommandBuffer { name = "Rive.DrainRetiredTextures" };
            }
            s_drainBuffer.Clear();
            s_drainBuffer.IssuePluginEventAndData(getDrainRenderImageReleasesCallback(),
                RenderLifetime.EventId, retireCanvasFrames ? new IntPtr(1) : IntPtr.Zero);
            Graphics.ExecuteCommandBuffer(s_drainBuffer);
        }

        private static void ForgetTicket(uint ticket)
        {
            try
            {
                riveRenderImageForgetTicket(ticket);
            }
            catch (DllNotFoundException) { }
            catch (EntryPointNotFoundException) { }
        }

        [DllImport(NativeLibrary.name)]
        [return: MarshalAs(UnmanagedType.U1)]
        private static extern bool riveRenderImageReleased(uint ticket);

        [DllImport(NativeLibrary.name)]
        private static extern void riveRenderImageForgetTicket(uint ticket);

        [DllImport(NativeLibrary.name)]
        private static extern uint riveRenderImageNextTicket();

        [DllImport(NativeLibrary.name)]
        private static extern IntPtr getDrainRenderImageReleasesCallback();
    }
}
#endif // RIVE_USING_EXPERIMENTAL
