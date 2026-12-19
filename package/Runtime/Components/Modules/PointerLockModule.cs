using UnityEngine;
#if ENABLE_INPUT_SYSTEM && RIVE_USING_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
#endif

namespace Rive.Components
{
    /// <summary>
    /// Locks the cursor for the widget whose state machine asks, through a
    /// drag listener or a script, and feeds it the mouse while it holds the
    /// lock. A locked cursor reaches no widget through the EventSystem, so
    /// the mouse is read here.
    /// </summary>
    internal sealed class PointerLockModule : FrameModule
    {
        private RivePanel m_panel;
        private RiveWidget m_widget;
        private WidgetCore m_core;
        private int m_pointerId;
        // The button held as the lock began, whose release ends a drag. Then the left.
        private int m_button;
        private CursorLockMode m_lockModeBefore;
        private bool m_visibleBefore;
        // Its replies are stale until the one to our answer lands.
        private WidgetCore m_answered;

        /// Whether this platform has a mouse to lock.
        internal static bool Supported => PointerLockInput.Supported;

        internal bool Holds(RivePanel panel) => !(m_widget is null) && ReferenceEquals(m_panel, panel);

        /// The reply to our answer landed, so the state machine's wish is current again.
        internal void Answered(WidgetCore core)
        {
            if (ReferenceEquals(m_answered, core))
            {
                m_answered = null;
            }
        }

        /// A pointer reply landed for the widget. Locks or frees the cursor
        /// to match what its state machine wants.
        internal void Landed(RiveWidget widget)
        {
            WidgetCore core = widget.Core;
            if (core == null || ReferenceEquals(m_answered, core))
            {
                return;
            }

            int? wanted = core.PointerLockWanted;
            if (ReferenceEquals(m_core, core))
            {
                if (wanted == null)
                {
                    Unlock();
                }
                return;
            }
            if (wanted == null)
            {
                return;
            }

            bool locked = m_widget is null && Supported && !PointerLockInput.Touching && Application.isFocused;
            if (locked)
            {
                m_panel = widget.RivePanel;
                m_widget = widget;
                m_core = core;
                m_pointerId = wanted.Value;
                m_button = PointerLockInput.Held;
                m_lockModeBefore = Cursor.lockState;
                m_visibleBefore = Cursor.visible;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            Answer(widget, core, wanted.Value, locked);
        }

        internal override void BeforeTick()
        {
            if (m_widget is null)
            {
                return;
            }
            bool held = Supported && Application.isFocused &&
                        Cursor.lockState == CursorLockMode.Locked && !PointerLockInput.Escape &&
                        m_panel != null && m_panel.isActiveAndEnabled && m_widget != null &&
                        m_widget.isActiveAndEnabled && m_widget.Status == WidgetStatus.Loaded && ReferenceEquals(m_widget.Core, m_core);
            if (!held)
            {
                Release();
                return;
            }

            PointerInputModule input = Orchestrator.Instance.PointerInput;
            bool sent = false;
            Vector2 delta = PointerLockInput.Delta;
            if (delta != Vector2.zero)
            {
                input.QueueLocked(
                    m_panel, m_widget, m_widget.ScreenToFrameDelta(delta), m_pointerId,
                    RiveWidget.PointerEventKind.MoveRelative);
                sent = true;
            }
            if (PointerLockInput.Pressed(m_button))
            {
                input.QueueLocked(m_panel, m_widget, Vector2.zero, m_pointerId, RiveWidget.PointerEventKind.Down);
                sent = true;
            }
            if (PointerLockInput.Released(m_button))
            {
                input.QueueLocked(m_panel, m_widget, Vector2.zero, m_pointerId, RiveWidget.PointerEventKind.Up);
                // Later presses come from the left button, as on a free cursor.
                m_button = 0;
                sent = true;
            }
            if (!sent)
            {
                // A script lets go whenever it likes, not only on a pointer event.
                input.QueueLocked(m_panel, m_widget, Vector2.zero, m_pointerId, RiveWidget.PointerEventKind.LockWish);
            }
        }

        internal override void OnPanelRemoved(RivePanel panel)
        {
            if (Holds(panel))
            {
                Release();
            }
        }

        internal override void Dispose()
        {
            Unlock();
        }

        /// Frees the cursor and tells the state machine it lost the pointer.
        internal void Release()
        {
            RiveWidget widget = m_widget;
            WidgetCore core = m_core;
            int pointerId = m_pointerId;
            Unlock();
            if (widget != null && ReferenceEquals(widget.Core, core))
            {
                Answer(widget, core, pointerId, false);
            }
        }

        private void Answer(RiveWidget widget, WidgetCore core, int pointerId, bool locked)
        {
            bool queued = Orchestrator.Instance != null && Orchestrator.Instance.PointerInput.QueueLocked(
                widget.RivePanel, widget, new Vector2(locked ? 1 : 0, 0), pointerId,
                RiveWidget.PointerEventKind.LockChanged);
            if (queued)
            {
                m_answered = core;
            }
        }

        private void Unlock()
        {
            if (m_widget is null)
            {
                return;
            }
            m_panel = null;
            m_widget = null;
            m_core = null;
            Cursor.lockState = m_lockModeBefore;
            Cursor.visible = m_visibleBefore;
        }
    }

    /// The mouse, read past a locked cursor, on whichever input backend the project has.
    /// Its buttons go by 0 for the left, 1 for the right and 2 for the middle.
    internal static class PointerLockInput
    {
#if ENABLE_INPUT_SYSTEM && RIVE_USING_INPUT_SYSTEM
        internal static bool Supported => Mouse.current != null;
        internal static Vector2 Delta => Mouse.current.delta.ReadValue();
        internal static int Held =>
            Button(0).isPressed ? 0 : Button(1).isPressed ? 1 : Button(2).isPressed ? 2 : 0;
        internal static bool Pressed(int button) => Button(button).wasPressedThisFrame;
        internal static bool Released(int button) => Button(button).wasReleasedThisFrame;
        private static ButtonControl Button(int button) =>
            button == 1 ? Mouse.current.rightButton :
            button == 2 ? Mouse.current.middleButton : Mouse.current.leftButton;
        internal static bool Escape => Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
        internal static bool Touching =>
            Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed;
#elif ENABLE_LEGACY_INPUT_MANAGER && UNITY_2023_1_OR_NEWER
        internal static bool Supported => Input.mousePresent;
        internal static Vector2 Delta => Input.mousePositionDelta;
        internal static int Held =>
            Input.GetMouseButton(0) ? 0 : Input.GetMouseButton(1) ? 1 : Input.GetMouseButton(2) ? 2 : 0;
        internal static bool Pressed(int button) => Input.GetMouseButtonDown(button);
        internal static bool Released(int button) => Input.GetMouseButtonUp(button);
        internal static bool Escape => Input.GetKeyDown(KeyCode.Escape);
        internal static bool Touching => Input.touchCount > 0;
#else
        internal static bool Supported => false;
        internal static Vector2 Delta => Vector2.zero;
        internal static int Held => 0;
        internal static bool Pressed(int button) => false;
        internal static bool Released(int button) => false;
        internal static bool Escape => false;
        internal static bool Touching => false;
#endif
    }
}
