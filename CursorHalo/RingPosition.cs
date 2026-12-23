using System.Numerics;

namespace CursorHalo;

internal sealed class RingPosition
{
    private Vector2? anchor;
    private Vector2? lastFree;
    private bool dragging;

    public Vector2? Resolve(Vector2? pointer, bool left, bool right, bool uiDrag, bool freeze)
    {
        if (!left && !right)
        {
            // The game can restore the pointer one frame after button release.
            var result = anchor ?? pointer;
            lastFree = result;
            anchor = null;
            dragging = false;
            return result;
        }

        if (!dragging)
        {
            dragging = true;
            // The first pressed frame may already contain relative camera motion.
            if (freeze && !uiDrag) anchor = lastFree ?? pointer;
        }
        return anchor ?? pointer;
    }

    public void Reset()
    {
        anchor = lastFree = null;
        dragging = false;
    }
}
