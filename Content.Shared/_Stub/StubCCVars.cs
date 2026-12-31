using Robust.Shared.Configuration;

namespace Content.Shared._Stub;

/// <summary>
/// Replicated CVars that drive the hub-stub lock screen and its copy/Discord actions.
/// Server configuration overrides these values and automatically pushes them to connected clients.
/// </summary>
[CVarDefs]
public sealed class StubCCVars
{
    /// <summary>
    /// Enables the full-screen hub stub overlay on clients and prevents entering lobby/gameplay UI.
    /// </summary>
    public static readonly CVarDef<bool> Enabled =
        CVarDef.Create("stub.enabled", true, CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Small eyebrow badge displayed above the main card title.
    /// </summary>
    public static readonly CVarDef<string> BadgeText =
        CVarDef.Create("stub.badge_text", "DISCORD HUB", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Primary heading displayed on the stub card.
    /// </summary>
    public static readonly CVarDef<string> Title =
        CVarDef.Create("stub.title", "REPLACE_ME: Server Title", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Descriptive body text displayed below the title.
    /// </summary>
    public static readonly CVarDef<string> Body =
        CVarDef.Create(
            "stub.body",
            "REPLACE_ME: Join our Discord community using the button below for announcements, live server status, and connection details.",
            CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Discord invite URL opened by the primary button and copied to the clipboard by the copy button.
    /// </summary>
    public static readonly CVarDef<string> DiscordUrl =
        CVarDef.Create("stub.discord_url", "https://discord.gg/REPLACE_ME", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Label text for the primary "Open Discord" button.
    /// </summary>
    public static readonly CVarDef<string> OpenButtonText =
        CVarDef.Create("stub.open_button_text", "Open Discord", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Label text for the secondary "Copy Link" button.
    /// </summary>
    public static readonly CVarDef<string> CopyButtonText =
        CVarDef.Create("stub.copy_button_text", "Copy Link", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Temporary label text shown on the copy button after the URL is copied.
    /// </summary>
    public static readonly CVarDef<string> CopiedButtonText =
        CVarDef.Create("stub.copied_button_text", "Copied!", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Controls whether the optional Disconnect button is shown on the stub screen.
    /// </summary>
    public static readonly CVarDef<bool> ShowDisconnectButton =
        CVarDef.Create("stub.show_disconnect_button", true, CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Label text for the optional Disconnect button.
    /// </summary>
    public static readonly CVarDef<string> DisconnectButtonText =
        CVarDef.Create("stub.disconnect_button_text", "Disconnect", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Subtle footer hint rendered below the action buttons.
    /// </summary>
    public static readonly CVarDef<string> FooterText =
        CVarDef.Create(
            "stub.footer_text",
            "Keep this window open or check Discord for the latest updates.",
            CVar.SERVER | CVar.REPLICATED);
}
