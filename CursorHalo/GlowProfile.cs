namespace CursorHalo;

internal static class GlowProfile
{
    // Combine adjacent strokes only when their edges are at most one pixel apart.
    // Keep the brighter inner strokes separate unless the glow is very narrow.
    public static int LayerCount(float spread) => spread <= 6 ? 6 : spread <= 12 ? 8 : 12;

    public static (float Offset, float Alpha) Layer(int index, int count, float strength)
    {
        int first = index < 12 - count ? 12 - 2 * index : count - index;
        float offset = first / 12f;
        float alpha = strength * .23f * (1.05f - offset);
        if (index >= 12 - count) return (offset, alpha);

        float inner = (first - 1) / 12f;
        float innerAlpha = strength * .23f * (1.05f - inner);
        // Preserve the combined opacity and weight the edge toward the brighter stroke.
        float weight = (1.05f - inner) / (2.1f - offset - inner);
        return (offset + (inner - offset) * weight, alpha + innerAlpha * (1 - alpha));
    }
}
