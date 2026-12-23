using System;
using System.Numerics;
using CursorHalo;

var ring = new RingPosition();
var start = new Vector2(238, 162);
var moved = new Vector2(220, 165);
void Check(Vector2 expected, Vector2 pointer, bool camera, bool left, bool right)
{
    if (ring.Resolve(pointer, camera, left, right) != expected)
        throw new Exception($"Expected {expected} for {pointer}, camera={camera}, L={left}, R={right}");
}

foreach (bool left in new[] { true, false })
{
    Check(start, start, false, left, !left);
    Check(start, moved, true, left, !left);
    Check(start, moved, true, true, true);
    Check(start, moved, false, !left, left);
    Check(moved, moved, false, false, false);
}
Check(start, start, false, true, false);
Check(moved, moved, false, true, false);
Check(moved, moved, false, false, false);
Check(start, start, true, true, false);
ring.Reset();
Check(moved, moved, true, true, false);
Console.WriteLine("Passed: left/right camera, overlap, release, UI drag, reset.");
