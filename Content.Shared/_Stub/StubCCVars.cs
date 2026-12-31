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
        CVarDef.Create("stub.badge_text", "LOCALDUTY • DISCORD", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Primary heading displayed on the stub card.
    /// </summary>
    public static readonly CVarDef<string> Title =
        CVarDef.Create("stub.title", "Прочтите!", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Descriptive body text displayed below the title.
    /// Kept server-only because MsgConVars caps replicated strings at 1024 UTF-8 bytes;
    /// the server sends the full text via <see cref="StubContentEvent"/>.
    /// </summary>
    public static readonly CVarDef<string> Body =
        CVarDef.Create(
            "stub.body",
            "Данный сервер не является игровым или основным.\n" +
            "LocalDuty - локальный проект, и он запускается на компьютере у одного человека.\n" +
            "В этом и был замысел проекта.\n" +
            "У меня нету какой-либо цели. Я просто веду локалку так, как захочу. Добавляю то, что хочу, и провожу раунды так, как захочу.\n" +
            "Разумеется я прислушиваюсь к мнению и желанию игроков.\n" +
            "Я беру контент из других сборок, аудио-файлы из разных игр или источников, дабы реализовать то или иное.\n" +
            "Я использую нейросеть, как инструмент.\n\n" +
            "На сервере достаточно контента для изучения, но за основу стоит Adventure Time.\n" +
            "Если вас заинтересовало, перейдите по ссылке.\n" +
            "Там вы можете задать различные вопросы, которые вас интересует.\n" +
            "Если хотите связаться лично:\n" +
            "Дискорд - bebranotyep.",
            CVar.SERVER);

    /// <summary>
    /// Discord invite URL opened by the primary button and copied to the clipboard by the copy button.
    /// </summary>
    public static readonly CVarDef<string> DiscordUrl =
        CVarDef.Create("stub.discord_url", "https://discord.gg/nPrxW7Yb6b", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Label text for the primary "Open Discord" button.
    /// </summary>
    public static readonly CVarDef<string> OpenButtonText =
        CVarDef.Create("stub.open_button_text", "Открыть Discord", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Label text for the secondary "Copy Link" button.
    /// </summary>
    public static readonly CVarDef<string> CopyButtonText =
        CVarDef.Create("stub.copy_button_text", "Скопировать ссылку", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Temporary label text shown on the copy button after the URL is copied.
    /// </summary>
    public static readonly CVarDef<string> CopiedButtonText =
        CVarDef.Create("stub.copied_button_text", "Скопировано!", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Controls whether the optional Disconnect button is shown on the stub screen.
    /// </summary>
    public static readonly CVarDef<bool> ShowDisconnectButton =
        CVarDef.Create("stub.show_disconnect_button", true, CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Label text for the optional Disconnect button.
    /// </summary>
    public static readonly CVarDef<string> DisconnectButtonText =
        CVarDef.Create("stub.disconnect_button_text", "Отключиться", CVar.SERVER | CVar.REPLICATED);

    /// <summary>
    /// Subtle footer hint rendered below the action buttons.
    /// </summary>
    public static readonly CVarDef<string> FooterText =
        CVarDef.Create(
            "stub.footer_text",
            "Нажмите на ссылку или кнопку ниже, чтобы открыть Discord в браузере.",
            CVar.SERVER | CVar.REPLICATED);
}
