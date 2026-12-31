using Robust.Shared.Serialization;

namespace Content.Shared._Stub;

/// <summary>
/// Server-to-client event delivering full hub-stub card content over RobustSerializer,
/// bypassing MsgConVars' 1024-byte UTF-8 limit on replicated string CVars.
/// </summary>
[Serializable, NetSerializable]
public sealed class StubContentEvent : EntityEventArgs
{
    public string BadgeText = string.Empty;
    public string Title = string.Empty;
    public string Body = string.Empty;
    public string DiscordUrl = string.Empty;
    public string OpenButtonText = string.Empty;
    public string CopyButtonText = string.Empty;
    public string CopiedButtonText = string.Empty;
    public bool ShowDisconnectButton = true;
    public string DisconnectButtonText = string.Empty;
    public string FooterText = string.Empty;
}
