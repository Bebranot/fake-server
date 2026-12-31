using Content.Server.GameTicking;
using Content.Shared._Stub;
using Content.Shared.GameTicking;
using Robust.Server.Player;
using Robust.Shared.Configuration;
using Robust.Shared.Enums;
using Robust.Shared.Player;

namespace Content.Server._Stub;

/// <summary>
/// Server-side hardening layer for the hub stub server.
/// Ensures no maps are loaded, no players spawn into gameplay, sends full stub card content,
/// and cleans up flood-guard state on disconnect.
/// </summary>
public sealed class StubServerHardeningSystem : EntitySystem
{
    [Dependency] private IConfigurationManager _cfg = default!;
    [Dependency] private IPlayerManager _playerManager = default!;

    public override void Initialize()
    {
        base.Initialize();

        SubscribeLocalEvent<LoadingMapsEvent>(OnLoadingMaps);
        SubscribeLocalEvent<PlayerBeforeSpawnEvent>(OnPlayerBeforeSpawn);
        _playerManager.PlayerStatusChanged += OnPlayerStatusChanged;

        Log.Info("Stub server hardening initialized: rounds, maps, spawning, chat, voting, and player commands disabled.");
    }

    public override void Shutdown()
    {
        base.Shutdown();
        _playerManager.PlayerStatusChanged -= OnPlayerStatusChanged;
    }

    private void OnLoadingMaps(LoadingMapsEvent ev)
    {
        ev.Maps.Clear();
    }

    private void OnPlayerBeforeSpawn(PlayerBeforeSpawnEvent ev)
    {
        // Mark handled so ServerGameTicker never proceeds to station spawning or entity creation.
        ev.Handled = true;
        StubServerGuard.RecordBlockedAction(ev.Player, "spawn");
    }

    private void OnPlayerStatusChanged(object? sender, SessionStatusEventArgs args)
    {
        if (args.NewStatus is SessionStatus.Connected or SessionStatus.InGame)
        {
            RaiseNetworkEvent(BuildStubContentEvent(), args.Session.Channel);
        }
        else if (args.NewStatus == SessionStatus.Disconnected)
        {
            StubServerGuard.ClearSession(args.Session.UserId);
        }
    }

    private StubContentEvent BuildStubContentEvent()
    {
        return new StubContentEvent
        {
            BadgeText = _cfg.GetCVar(StubCCVars.BadgeText),
            Title = _cfg.GetCVar(StubCCVars.Title),
            Body = _cfg.GetCVar(StubCCVars.Body),
            DiscordUrl = _cfg.GetCVar(StubCCVars.DiscordUrl),
            OpenButtonText = _cfg.GetCVar(StubCCVars.OpenButtonText),
            CopyButtonText = _cfg.GetCVar(StubCCVars.CopyButtonText),
            CopiedButtonText = _cfg.GetCVar(StubCCVars.CopiedButtonText),
            ShowDisconnectButton = _cfg.GetCVar(StubCCVars.ShowDisconnectButton),
            DisconnectButtonText = _cfg.GetCVar(StubCCVars.DisconnectButtonText),
            FooterText = _cfg.GetCVar(StubCCVars.FooterText),
        };
    }
}
