using System;
using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Configuration;
using Dalamud.Game.Command;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;
using FFXIVClientStructs.FFXIV.Client.UI;
using FFXIVClientStructs.FFXIV.Client.Game.Control;

namespace CursorHalo;

[Serializable]
public sealed class Settings : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public bool Enabled = true;
    public float Radius = 21;
    public float Width = 3;
    public Vector4 Color = new(1, 1, .9f, 1);
    public bool Glow;
    public Vector4 GlowColor = new(.28f, .8f, 1, .85f);
    public float Spread = 10;
    public bool Pulse;
    public bool Cycle;
}

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/cursorhalo";
    private readonly IDalamudPluginInterface host;
    private readonly ICommandManager commands;
    private readonly IClientState client;
    private readonly RingPosition ring = new();
    private Settings settings;
    private bool open, dirty;

    public Plugin(IDalamudPluginInterface host, ICommandManager commands, IClientState client)
    {
        this.host = host;
        this.commands = commands;
        this.client = client;
        settings = host.GetPluginConfig() as Settings ?? new();
        commands.AddHandler(Command, new CommandInfo(OnCommand) { HelpMessage = "Open Cursor Halo settings. Use on, off or toggle for quick access." });
        host.UiBuilder.Draw += Draw;
        host.UiBuilder.OpenConfigUi += Show;
        host.UiBuilder.OpenMainUi += Show;
    }

    private void Show() => open = true;

    private void OnCommand(string command, string args)
    {
        switch (args.Trim().ToLowerInvariant())
        {
            case "on": settings.Enabled = true; break;
            case "off": settings.Enabled = false; break;
            case "toggle": settings.Enabled = !settings.Enabled; break;
            default: open = !open; return;
        }
        dirty = true;
    }

    private void Save()
    {
        if (!dirty) return;
        host.SavePluginConfig(settings);
        dirty = false;
    }

    private unsafe void Draw()
    {
        if (open) DrawSettings();
        if (dirty && (!open || !ImGui.IsMouseDown(ImGuiMouseButton.Left))) Save();
        if (!settings.Enabled || !client.IsLoggedIn)
        {
            ring.Reset();
            return;
        }

        var pos = ImGui.GetMousePos();
        var viewport = ImGui.GetMainViewport();
        var input = InputManager.Instance();
        var left = ImGui.IsMouseDown(ImGuiMouseButton.Left);
        var right = ImGui.IsMouseDown(ImGuiMouseButton.Right);
        // FFXIV's camera controller distinguishes world input from UI drags.
        bool cameraDrag = input != null && (input->MouseDragActive || input->HeldMouseButtons != 0)
                          && !ImGui.GetIO().WantCaptureMouse;
        if (!ImGui.IsMousePosValid())
        {
            ring.Reset();
            return;
        }
        pos = ring.Resolve(pos, cameraDrag, left, right);
        var local = pos - viewport.Pos;
        if (!(local.X >= 0 && local.Y >= 0 && local.X < viewport.Size.X && local.Y < viewport.Size.Y)) return;
        var ui = RaptureAtkModule.Instance();
        if (ui == null || !ui->IsCursorVisible()) return;
        Paint(ImGui.GetForegroundDrawList(viewport), pos);
    }

    private void Paint(ImDrawListPtr draw, Vector2 center)
    {
        var s = settings;
        float radius = Math.Clamp(s.Radius, 8, 100);
        float width = Math.Clamp(s.Width, 1, 10);
        var color = s.Color;
        double time = ImGui.GetTime();
        if (s.Cycle)
        {
            float phase = (float)(time % 8 / 8 * Math.Tau);
            static float Channel(float angle) => .58f + .42f * MathF.Cos(angle);
            color = new(Channel(phase), Channel(phase - MathF.Tau / 3), Channel(phase + MathF.Tau / 3), color.W);
        }

        if (s.Glow)
        {
            var glow = s.GlowColor;
            float strength = glow.W * (s.Pulse ? .68f + .32f * MathF.Sin((float)(time % 2 * Math.PI)) : 1);
            float spread = Math.Min(Math.Clamp(s.Spread, 1, 30), radius - width / 2 - 1);
            // Overlapping translucent strokes give a soft falloff on both edges.
            for (int i = 12; i > 0; --i)
            {
                float t = i / 12f;
                glow.W = strength * .23f * (1.05f - t);
                draw.AddCircle(center, radius, ImGui.ColorConvertFloat4ToU32(glow), 0, width + 2 * spread * t);
            }
        }
        draw.AddCircle(center, radius, ImGui.ColorConvertFloat4ToU32(color), 0, width);
    }

    private void DrawSettings()
    {
        bool visible = ImGui.Begin("Cursor Halo", ref open, ImGuiWindowFlags.AlwaysAutoResize);
        try
        {
            if (!visible) return;
            ImGui.PushItemWidth(ImGui.GetFontSize() * 14);
            var s = settings;
            dirty |= ImGui.Checkbox("Enabled", ref s.Enabled);
            ImGui.Separator();
            dirty |= ImGui.SliderFloat("Radius", ref s.Radius, 8, 100, "%.0f px", ImGuiSliderFlags.AlwaysClamp);
            dirty |= ImGui.SliderFloat("Thickness", ref s.Width, 1, 10, "%.1f px", ImGuiSliderFlags.AlwaysClamp);
            const ImGuiColorEditFlags flags = ImGuiColorEditFlags.AlphaBar | ImGuiColorEditFlags.DisplayHex;
            dirty |= ImGui.ColorEdit4("Ring color", ref s.Color, flags);
            dirty |= ImGui.Checkbox("Cycle ring colors", ref s.Cycle);
            ImGui.Separator();
            dirty |= ImGui.Checkbox("Glow", ref s.Glow);
            if (s.Glow)
            {
                dirty |= ImGui.ColorEdit4("Glow color", ref s.GlowColor, flags);
                dirty |= ImGui.SliderFloat("Glow size", ref s.Spread, 1, 30, "%.0f px", ImGuiSliderFlags.AlwaysClamp);
                dirty |= ImGui.Checkbox("Pulse glow", ref s.Pulse);
            }
            ImGui.Separator();
            ImGui.PopItemWidth();
            if (ImGui.Button("Restore defaults"))
            {
                settings = new();
                dirty = true;
            }
        }
        finally { ImGui.End(); }
    }

    public void Dispose()
    {
        host.UiBuilder.Draw -= Draw;
        host.UiBuilder.OpenConfigUi -= Show;
        host.UiBuilder.OpenMainUi -= Show;
        commands.RemoveHandler(Command);
        Save();
    }
}
