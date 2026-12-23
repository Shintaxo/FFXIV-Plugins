using System.Numerics;

namespace CursorHalo;

internal sealed class RingPosition
{
    private Vector2? press;
    private bool anchored;

    public Vector2 Resolve(Vector2 pointer, bool cameraDrag, bool left, bool right)
    {
        // Keep the first anchor across button changes and brief gaps in drag detection.
        if (!left && !right)
        {
            Reset();
            return pointer;
        }

        press ??= pointer;
        anchored |= cameraDrag;
        return anchored ? press.Value : pointer;
    }

    public void Reset()
    {
        press = null;
        anchored = false;
    }
}
