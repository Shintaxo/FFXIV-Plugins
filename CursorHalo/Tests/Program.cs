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
