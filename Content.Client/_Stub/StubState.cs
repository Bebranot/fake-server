using Content.Client.UserInterface.Systems.Chat;
using Content.Shared._Stub;
using Robust.Client.UserInterface;
using Robust.Shared.Configuration;
using Robust.Shared.Timing;

namespace Content.Client._Stub;

/// <summary>
/// Locked client state that keeps connected players on <see cref="StubScreen"/>
/// and keeps replicated CVar changes reflected live.
/// </summary>
public sealed class StubState : Robust.Client.State.State
{
    [Dependency] private readonly IConfigurationManager _cfg = default!;
    [Dependency] private readonly IEntitySystemManager _sysMan = default!;
    [Dependency] private readonly IUserInterfaceManager _uiManager = default!;

    protected override Type? LinkedScreenType => typeof(StubScreen);

    private StubScreen? _screen;
    private StubClientSystem? _stubSys;

    protected override void Startup()
    {
        if (_uiManager.ActiveScreen is not StubScreen screen)
            return;

        _screen = screen;
        _uiManager.ClearWindows();
        _uiManager.GetUIController<ChatUIController>().SetMainChat(false);

        _cfg.OnValueChanged(StubCCVars.BadgeText, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.Title, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.DiscordUrl, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.OpenButtonText, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.CopyButtonText, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.CopiedButtonText, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.ShowDisconnectButton, OnBoolCVarChanged);
        _cfg.OnValueChanged(StubCCVars.DisconnectButtonText, OnStringCVarChanged);
        _cfg.OnValueChanged(StubCCVars.FooterText, OnStringCVarChanged);

        _screen.RefreshFromConfig();

        if (_sysMan.TryGetEntitySystem<StubClientSystem>(out var stubSys))
        {
            _stubSys = stubSys;
            _stubSys.ContentUpdated += OnContentUpdated;
            if (_stubSys.LatestContent != null)
                _screen.ApplyContent(_stubSys.LatestContent);
        }
    }

    protected override void Shutdown()
    {
        _cfg.UnsubValueChanged(StubCCVars.BadgeText, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.Title, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.DiscordUrl, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.OpenButtonText, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.CopyButtonText, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.CopiedButtonText, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.ShowDisconnectButton, OnBoolCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.DisconnectButtonText, OnStringCVarChanged);
        _cfg.UnsubValueChanged(StubCCVars.FooterText, OnStringCVarChanged);

        if (_stubSys != null)
        {
            _stubSys.ContentUpdated -= OnContentUpdated;
            _stubSys = null;
        }

        _screen = null;
    }

    private void OnContentUpdated(StubContentEvent content) => _screen?.ApplyContent(content);

    public override void FrameUpdate(FrameEventArgs e)
    {
        _screen?.Tick(e.DeltaSeconds);
    }

    private void OnStringCVarChanged(string _) => _screen?.RefreshFromConfig();
    private void OnBoolCVarChanged(bool _) => _screen?.RefreshFromConfig();
}
