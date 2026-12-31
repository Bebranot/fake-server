using Content.Shared._Stub;

namespace Content.Client._Stub;

/// <summary>
/// Receives full hub-stub card content from the server and caches it for <see cref="StubState"/>.
/// </summary>
public sealed class StubClientSystem : EntitySystem
{
    public StubContentEvent? LatestContent { get; private set; }

    public event Action<StubContentEvent>? ContentUpdated;

    public override void Initialize()
    {
        base.Initialize();
        SubscribeNetworkEvent<StubContentEvent>(OnStubContent);
    }

    private void OnStubContent(StubContentEvent ev)
    {
        LatestContent = ev;
        ContentUpdated?.Invoke(ev);
    }
}
