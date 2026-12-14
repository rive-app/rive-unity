namespace Rive
{
    internal static class ObsoleteMessages
    {
        internal const string Inputs =
            "State machine inputs will be removed in a future version. Please use data binding instead.";

        internal const string HandleCallbacks =
            "HandleCallbacks will be removed in a future version. Widgets deliver OnValueChanged after each advance on their own.";

        internal const string DrawingWithoutTarget =
            "Drawing without a RenderTexture will be removed in a future version. Pass a RenderTexture to the RenderQueue, or call UpdateTexture before drawing, then blit or display it.";

        internal const string PresentingRenderer =
            "Presenting a Renderer yourself will be removed in a future version. Use a RivePanel or RiveWidget.";
    }
}
