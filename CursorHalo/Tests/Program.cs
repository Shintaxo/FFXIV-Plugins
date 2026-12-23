using System;
using System.Numerics;
using CursorHalo;

var ring = new RingPosition();
var start = new Vector2(131, 197);
var moved = new Vector2(274, 201);
void Check(Vector2? expected, Vector2? pointer, bool left = false, bool right = false,
           bool ui = false, bool freeze = true)
{
    var actual = ring.Resolve(pointer, left, right, ui, freeze);
    if (actual != expected)
        throw new Exception($"Expected {expected}, got {actual}, L={left}, R={right}");
}

foreach (bool left in new[] { true, false })
{
    Check(start, start);
    Check(start, moved, left, !left);
    for (int i = 0; i < 250; i++)
        Check(start, i % 7 == 0 ? null : new Vector2(i, 200-i), left, !left, i % 2 == 0);
    Check(start, null, true, true);
    Check(start, moved, !left, left);
    Check(start, moved);
    Check(moved, moved);
}
Check(start, start, true, false, true);
Check(moved, moved, true);
Check(start, start);
Check(moved, moved, true, freeze: false);
ring.Reset();
Check(moved, moved, false, true);
ring.Reset();
Check(null, null);
Check(start, start, true);
Console.WriteLine("Passed: first-frame movement, 500 drag frames, invalid pointer, button overlap, release, UI, opt-out, reset.");

foreach (var (enabled, combatOnly, expected) in new[]
{
    (true, false, new[] { true, true, true }),
    (true, true, new[] { false, true, false }),
    (false, false, new[] { false, false, false }),
    (false, true, new[] { false, false, false }),
})
{
    for (int i = 0; i < expected.Length; i++)
        if (RingVisibility.ShouldShow(enabled, combatOnly, i == 1) != expected[i])
            throw new Exception($"Visibility failed: enabled={enabled}, combatOnly={combatOnly}, step={i}");
}
Console.WriteLine("Passed: combat entry and exit with all visibility settings.");

foreach (var (spread, count) in new[] { (1f, 6), (6f, 6), (6.1f, 8), (10f, 8), (12f, 8), (12.1f, 12), (30f, 12) })
{
    if (GlowProfile.LayerCount(spread) != count) throw new Exception("Unexpected glow layer count");
    for (int step = 0; step <= 100; step++)
    {
        float strength = step / 100f, original = 1, optimized = 1, previous = 2;
        for (int i = 12; i > 0; i--)
            original *= 1 - strength * .23f * (1.05f - i / 12f);
        for (int i = 0; i < count; i++)
        {
            var (offset, alpha) = GlowProfile.Layer(i, count, strength);
            if (!(offset > 0 && offset <= 1 && offset < previous && alpha >= 0 && alpha <= 1))
                throw new Exception("Invalid glow layer");
            optimized *= 1 - alpha;
            previous = offset;
        }
        if (Math.Abs(original - optimized) > 1e-6f) throw new Exception("Glow opacity changed");
    }
}
Console.WriteLine("Passed: glow widths, ordering and combined opacity across 707 cases.");
