using Content.Shared._Stub;
using Robust.Client.Graphics;
using Robust.Client.ResourceManagement;
using Robust.Client.UserInterface;
using Robust.Client.UserInterface.Controls;
using Robust.Shared.Configuration;
using Robust.Shared.Network;
using Robust.Shared.Utility;
using static Content.Client.Stylesheets.StylesheetHelpers;
using static Robust.Client.UserInterface.Controls.BoxContainer;

namespace Content.Client._Stub;

/// <summary>
/// Full-screen dark slate hub stub overlay displayed in place of lobby and gameplay screens.
/// Offers only the configured Discord action, link copy with temporary feedback, and optional disconnect.
/// </summary>
public sealed class StubScreen : UIScreen
{
    private const float CopiedResetSeconds = 2.2f;

    private static readonly Color BgBackdrop = Color.FromHex("#0B0F19");
    private static readonly Color BgCard = Color.FromHex("#111827");
    private static readonly Color BgUrlBox = Color.FromHex("#0D1321");
    private static readonly Color BorderCard = Color.FromHex("#243044");
    private static readonly Color BorderSubtle = Color.FromHex("#1E293B");
    private static readonly Color DividerColor = Color.FromHex("#1F2937");

    private static readonly Color TextPrimary = Color.FromHex("#F8FAFC");
    private static readonly Color TextBody = Color.FromHex("#CBD5E1");
    private static readonly Color TextMuted = Color.FromHex("#94A3B8");
    private static readonly Color TextSubtle = Color.FromHex("#64748B");

    private static readonly Color AccentBase = Color.FromHex("#5865F2");
    private static readonly Color AccentHover = Color.FromHex("#6875F5");
    private static readonly Color AccentPressed = Color.FromHex("#4752C4");
    private static readonly Color BadgeBg = Color.FromHex("#5865F224");
    private static readonly Color BadgeBorder = Color.FromHex("#5865F266");
    private static readonly Color BadgeText = Color.FromHex("#A5B4FC");

    private static readonly Color SecondaryBg = Color.FromHex("#1E293B");
    private static readonly Color SecondaryHover = Color.FromHex("#283548");
    private static readonly Color SecondaryPressed = Color.FromHex("#162032");
    private static readonly Color SecondaryBorder = Color.FromHex("#334155");

    private static readonly Color CopiedBg = Color.FromHex("#064E3B");
    private static readonly Color CopiedHover = Color.FromHex("#065F46");
    private static readonly Color CopiedBorder = Color.FromHex("#10B981");
    private static readonly Color CopiedText = Color.FromHex("#A7F3D0");

    private static readonly Color GhostHover = Color.FromHex("#1E293B88");
    private static readonly Color GhostPressed = Color.FromHex("#1E293BCC");

    private const string ClassPrimaryBtn = "stub-primary-btn";
    private const string ClassSecondaryBtn = "stub-secondary-btn";
    private const string ClassCopiedBtn = "stub-copied-btn";
    private const string ClassDisconnectBtn = "stub-disconnect-btn";
    private const string ClassUrlLinkBtn = "stub-url-link-btn";
    private const string ClassTitleText = "stub-title-text";
    private const string ClassBodyText = "stub-body-text";
    private const string ClassFooterText = "stub-footer-text";

    [Dependency] private readonly IConfigurationManager _cfg = default!;
    [Dependency] private readonly IUriOpener _uriOpener = default!;
    [Dependency] private readonly IClipboardManager _clipboard = default!;
    [Dependency] private readonly IClientNetManager _netManager = default!;
    [Dependency] private readonly IResourceCache _resourceCache = default!;

    private readonly PanelContainer _badgePanel;
    private readonly Label _badgeLabel;
    private readonly RichTextLabel _titleLabel;
    private readonly RichTextLabel _bodyLabel;
    private readonly Button _urlButton;
    private readonly Button _openButton;
    private readonly Button _copyButton;
    private readonly Button _disconnectButton;
    private readonly RichTextLabel _footerLabel;

    private string _currentUrl = string.Empty;
    private string _copyDefaultText = "Copy Link";
    private string _copiedFeedbackText = "Copied!";
    private float _copiedTimer;

    public StubScreen()
    {
        IoCManager.InjectDependencies(this);

        MouseFilter = MouseFilterMode.Stop;
        HorizontalExpand = true;
        VerticalExpand = true;

        var fontRegularRes = _resourceCache.GetResource<FontResource>("/Fonts/NotoSans/NotoSans-Regular.ttf");
        var fontBoldRes = _resourceCache.GetResource<FontResource>("/Fonts/NotoSans/NotoSans-Bold.ttf");
        var fontMonoRes = _resourceCache.GetResource<FontResource>("/Fonts/RobotoMono/RobotoMono-Regular.ttf");

        var fontBadge = new VectorFont(fontBoldRes, 11);
        var fontTitle = new VectorFont(fontBoldRes, 24);
        var fontBody = new VectorFont(fontRegularRes, 14);
        var fontUrl = new VectorFont(fontMonoRes, 12);
        var fontButton = new VectorFont(fontBoldRes, 14);
        var fontButtonSmall = new VectorFont(fontRegularRes, 12);
        var fontFooter = new VectorFont(fontRegularRes, 11);

        Stylesheet = BuildStylesheet(fontButton, fontButtonSmall, fontUrl, fontTitle, fontBody, fontFooter);

        // Full-viewport backdrop blocking all pointer input to anything underneath.
        var backdrop = new PanelContainer
        {
            HorizontalExpand = true,
            VerticalExpand = true,
            MouseFilter = MouseFilterMode.Stop,
            PanelOverride = new StyleBoxFlat { BackgroundColor = BgBackdrop },
        };
        AddChild(backdrop);
        SetAnchorPreset(backdrop, LayoutPreset.Wide);

        var centerWrapper = new BoxContainer
        {
            Orientation = LayoutOrientation.Vertical,
            HorizontalExpand = true,
            VerticalExpand = true,
            Align = AlignMode.Center,
            Margin = new Thickness(24),
        };
        backdrop.AddChild(centerWrapper);

        var card = new PanelContainer
        {
            HorizontalAlignment = HAlignment.Center,
            VerticalAlignment = VAlignment.Center,
            MinWidth = 340,
            MaxWidth = 660,
            PanelOverride = new StyleBoxFlat
            {
                BackgroundColor = BgCard,
                BorderColor = BorderCard,
                BorderThickness = new Thickness(1),
            },
        };
        centerWrapper.AddChild(card);

        var cardStack = new BoxContainer
        {
            Orientation = LayoutOrientation.Vertical,
            HorizontalExpand = true,
        };
        card.AddChild(cardStack);

        // Crisp accent bar across the top edge of the card.
        cardStack.AddChild(new PanelContainer
        {
            HorizontalExpand = true,
            MinHeight = 3,
            PanelOverride = new StyleBoxFlat { BackgroundColor = AccentBase },
        });

        var content = new BoxContainer
        {
            Orientation = LayoutOrientation.Vertical,
            HorizontalExpand = true,
            Margin = new Thickness(36, 30, 36, 26),
            SeparationOverride = 16,
        };
        cardStack.AddChild(content);

        // Eyebrow badge.
        _badgeLabel = new Label
        {
            FontOverride = fontBadge,
            FontColorOverride = BadgeText,
            Align = Label.AlignMode.Center,
        };

        _badgePanel = new PanelContainer
        {
            HorizontalAlignment = HAlignment.Center,
            PanelOverride = new StyleBoxFlat
            {
                BackgroundColor = BadgeBg,
                BorderColor = BadgeBorder,
                BorderThickness = new Thickness(1),
                ContentMarginLeftOverride = 12,
                ContentMarginRightOverride = 12,
                ContentMarginTopOverride = 4,
                ContentMarginBottomOverride = 4,
            },
            Children = { _badgeLabel },
        };
        content.AddChild(_badgePanel);

        // Primary heading.
        _titleLabel = new RichTextLabel
        {
            HorizontalExpand = true,
            StyleClasses = { ClassTitleText },
        };
        content.AddChild(_titleLabel);

        // Subtle divider.
        content.AddChild(new PanelContainer
        {
            HorizontalExpand = true,
            MinHeight = 1,
            Margin = new Thickness(0, 2, 0, 2),
            PanelOverride = new StyleBoxFlat { BackgroundColor = DividerColor },
        });

        // Body message.
        _bodyLabel = new RichTextLabel
        {
            HorizontalExpand = true,
            StyleClasses = { ClassBodyText },
        };
        content.AddChild(_bodyLabel);

        // Clickable URL link button (opens invite in system browser).
        _urlButton = new Button
        {
            HorizontalExpand = true,
            MinHeight = 38,
            Margin = new Thickness(0, 4, 0, 2),
            TextAlign = Label.AlignMode.Center,
            StyleClasses = { ClassUrlLinkBtn },
        };
        _urlButton.OnPressed += OnOpenPressed;
        content.AddChild(_urlButton);

        // Action buttons.
        var actionsRow = new BoxContainer
        {
            Orientation = LayoutOrientation.Horizontal,
            HorizontalExpand = true,
            SeparationOverride = 12,
            Margin = new Thickness(0, 4, 0, 0),
        };
        content.AddChild(actionsRow);

        _openButton = new Button
        {
            HorizontalExpand = true,
            MinHeight = 42,
            TextAlign = Label.AlignMode.Center,
            StyleClasses = { ClassPrimaryBtn },
        };
        _openButton.OnPressed += OnOpenPressed;
        actionsRow.AddChild(_openButton);

        _copyButton = new Button
        {
            HorizontalExpand = true,
            MinHeight = 42,
            TextAlign = Label.AlignMode.Center,
            StyleClasses = { ClassSecondaryBtn },
        };
        _copyButton.OnPressed += OnCopyPressed;
        actionsRow.AddChild(_copyButton);

        // Optional muted disconnect button.
        _disconnectButton = new Button
        {
            HorizontalAlignment = HAlignment.Center,
            MinWidth = 140,
            MinHeight = 32,
            Margin = new Thickness(0, 4, 0, 0),
            TextAlign = Label.AlignMode.Center,
            StyleClasses = { ClassDisconnectBtn },
        };
        _disconnectButton.OnPressed += OnDisconnectPressed;
        content.AddChild(_disconnectButton);

        // Footer hint.
        _footerLabel = new RichTextLabel
        {
            HorizontalExpand = true,
            StyleClasses = { ClassFooterText },
            Margin = new Thickness(0, 2, 0, 0),
        };
        content.AddChild(_footerLabel);

        RefreshFromConfig();
    }

    public void ApplyContent(StubContentEvent content)
    {
        var badge = content.BadgeText.Trim();
        _badgePanel.Visible = !string.IsNullOrEmpty(badge);
        _badgeLabel.Text = badge.ToUpperInvariant();

        _titleLabel.SetMessage(BuildCenteredMessage(content.Title, TextPrimary));
        _bodyLabel.SetMessage(BuildCenteredMessage(content.Body, TextBody));

        _currentUrl = content.DiscordUrl.Trim();
        var hasValidUrl = IsSafeHttpUrl(_currentUrl);
        _urlButton.Visible = !string.IsNullOrEmpty(_currentUrl);
        _urlButton.Text = _currentUrl;
        _urlButton.Disabled = !hasValidUrl;

        _openButton.Text = content.OpenButtonText;
        _openButton.Disabled = !hasValidUrl;

        _copyDefaultText = content.CopyButtonText;
        _copiedFeedbackText = content.CopiedButtonText;
        _copyButton.Disabled = string.IsNullOrEmpty(_currentUrl);
        _copyButton.Text = _copiedTimer <= 0f ? _copyDefaultText : _copiedFeedbackText;

        _disconnectButton.Visible = content.ShowDisconnectButton;
        _disconnectButton.Text = content.DisconnectButtonText;

        var footer = content.FooterText.Trim();
        _footerLabel.Visible = !string.IsNullOrEmpty(footer);
        _footerLabel.SetMessage(BuildCenteredMessage(footer, TextSubtle));
    }

    public void RefreshFromConfig()
    {
        var badge = _cfg.GetCVar(StubCCVars.BadgeText).Trim();
        _badgePanel.Visible = !string.IsNullOrEmpty(badge);
        _badgeLabel.Text = badge.ToUpperInvariant();

        var title = _cfg.GetCVar(StubCCVars.Title);
        _titleLabel.SetMessage(BuildCenteredMessage(title, TextPrimary));

        var body = _cfg.GetCVar(StubCCVars.Body);
        _bodyLabel.SetMessage(BuildCenteredMessage(body, TextBody));

        _currentUrl = _cfg.GetCVar(StubCCVars.DiscordUrl).Trim();
        var hasValidUrl = IsSafeHttpUrl(_currentUrl);
        _urlButton.Visible = !string.IsNullOrEmpty(_currentUrl);
        _urlButton.Text = _currentUrl;
        _urlButton.Disabled = !hasValidUrl;

        _openButton.Text = _cfg.GetCVar(StubCCVars.OpenButtonText);
        _openButton.Disabled = !hasValidUrl;

        _copyDefaultText = _cfg.GetCVar(StubCCVars.CopyButtonText);
        _copiedFeedbackText = _cfg.GetCVar(StubCCVars.CopiedButtonText);
        _copyButton.Disabled = string.IsNullOrEmpty(_currentUrl);

        if (_copiedTimer <= 0f)
        {
            _copyButton.Text = _copyDefaultText;
        }
        else
        {
            _copyButton.Text = _copiedFeedbackText;
        }

        _disconnectButton.Visible = _cfg.GetCVar(StubCCVars.ShowDisconnectButton);
        _disconnectButton.Text = _cfg.GetCVar(StubCCVars.DisconnectButtonText);

        var footer = _cfg.GetCVar(StubCCVars.FooterText).Trim();
        _footerLabel.Visible = !string.IsNullOrEmpty(footer);
        _footerLabel.SetMessage(BuildCenteredMessage(footer, TextSubtle));
    }

    public void Tick(float deltaSeconds)
    {
        if (_copiedTimer <= 0f)
            return;

        _copiedTimer -= deltaSeconds;
        if (_copiedTimer <= 0f)
        {
            _copiedTimer = 0f;
            ResetCopyButtonVisual();
        }
    }

    private void OnOpenPressed(BaseButton.ButtonEventArgs args)
    {
        if (!IsSafeHttpUrl(_currentUrl))
            return;

        _uriOpener.OpenUri(_currentUrl);
    }

    private void OnCopyPressed(BaseButton.ButtonEventArgs args)
    {
        if (string.IsNullOrEmpty(_currentUrl))
            return;

        _clipboard.SetText(_currentUrl);
        _copiedTimer = CopiedResetSeconds;
        _copyButton.Text = _copiedFeedbackText;
        _copyButton.RemoveStyleClass(ClassSecondaryBtn);
        _copyButton.AddStyleClass(ClassCopiedBtn);
    }

    private void OnDisconnectPressed(BaseButton.ButtonEventArgs args)
    {
        // Disconnect directly via IClientNetManager so it works even with all console commands disabled.
        _netManager.ClientDisconnect("Disconnected by user.");
    }

    private void ResetCopyButtonVisual()
    {
        _copyButton.Text = _copyDefaultText;
        _copyButton.RemoveStyleClass(ClassCopiedBtn);
        _copyButton.AddStyleClass(ClassSecondaryBtn);
    }

    private static bool IsSafeHttpUrl(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return false;

        return url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
               || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase);
    }

    private static FormattedMessage BuildCenteredMessage(string text, Color color)
    {
        var msg = new FormattedMessage();
        msg.PushColor(color);
        msg.AddText(text);
        msg.Pop();
        return msg;
    }

    private static Stylesheet BuildStylesheet(
        Font buttonFont,
        Font smallButtonFont,
        Font urlFont,
        Font titleFont,
        Font bodyFont,
        Font footerFont)
    {
        var primaryNormal = MakeButtonBox(AccentBase, AccentBase, 1, 18, 10);
        var primaryHover = MakeButtonBox(AccentHover, AccentHover, 1, 18, 10);
        var primaryPressed = MakeButtonBox(AccentPressed, AccentPressed, 1, 18, 10);
        var primaryDisabled = MakeButtonBox(SecondaryBg, BorderSubtle, 1, 18, 10);

        var secondaryNormal = MakeButtonBox(SecondaryBg, SecondaryBorder, 1, 18, 10);
        var secondaryHover = MakeButtonBox(SecondaryHover, SecondaryBorder, 1, 18, 10);
        var secondaryPressed = MakeButtonBox(SecondaryPressed, SecondaryBorder, 1, 18, 10);
        var secondaryDisabled = MakeButtonBox(BgUrlBox, BorderSubtle, 1, 18, 10);

        var copiedNormal = MakeButtonBox(CopiedBg, CopiedBorder, 1, 18, 10);
        var copiedHover = MakeButtonBox(CopiedHover, CopiedBorder, 1, 18, 10);
        var copiedPressed = MakeButtonBox(CopiedBg, CopiedBorder, 1, 18, 10);

        var urlNormal = MakeButtonBox(BgUrlBox, BorderSubtle, 1, 14, 10);
        var urlHover = MakeButtonBox(SecondaryBg, AccentBase, 1, 14, 10);
        var urlPressed = MakeButtonBox(SecondaryPressed, AccentPressed, 1, 14, 10);

        var ghostNormal = MakeButtonBox(Color.Transparent, BorderSubtle, 1, 14, 6);
        var ghostHover = MakeButtonBox(GhostHover, SecondaryBorder, 1, 14, 6);
        var ghostPressed = MakeButtonBox(GhostPressed, SecondaryBorder, 1, 14, 6);

        return new Stylesheet(new StyleRule[]
        {
            // RichTextLabel typography.
            E<RichTextLabel>().Class(ClassTitleText).Font(titleFont).Prop(nameof(RichTextLabel.LineHeightScale), 1.2f),
            E<RichTextLabel>().Class(ClassBodyText).Font(bodyFont).Prop(nameof(RichTextLabel.LineHeightScale), 1.35f),
            E<RichTextLabel>().Class(ClassFooterText).Font(footerFont).Prop(nameof(RichTextLabel.LineHeightScale), 1.25f),

            // Clickable Discord URL strip.
            E<ContainerButton>().Class(ClassUrlLinkBtn).PseudoNormal().Box(urlNormal),
            E<ContainerButton>().Class(ClassUrlLinkBtn).PseudoHovered().Box(urlHover),
            E<ContainerButton>().Class(ClassUrlLinkBtn).PseudoPressed().Box(urlPressed),
            E<ContainerButton>().Class(ClassUrlLinkBtn).PseudoDisabled().Box(urlNormal),
            E<ContainerButton>().Class(ClassUrlLinkBtn).ParentOf(E<Label>()).Font(urlFont).FontColor(BadgeText),

            // Primary (Open Discord) button.
            E<ContainerButton>().Class(ClassPrimaryBtn).PseudoNormal().Box(primaryNormal),
            E<ContainerButton>().Class(ClassPrimaryBtn).PseudoHovered().Box(primaryHover),
            E<ContainerButton>().Class(ClassPrimaryBtn).PseudoPressed().Box(primaryPressed),
            E<ContainerButton>().Class(ClassPrimaryBtn).PseudoDisabled().Box(primaryDisabled),
            E<ContainerButton>().Class(ClassPrimaryBtn).ParentOf(E<Label>()).Font(buttonFont).FontColor(Color.White),

            // Secondary (Copy Link) button.
            E<ContainerButton>().Class(ClassSecondaryBtn).PseudoNormal().Box(secondaryNormal),
            E<ContainerButton>().Class(ClassSecondaryBtn).PseudoHovered().Box(secondaryHover),
            E<ContainerButton>().Class(ClassSecondaryBtn).PseudoPressed().Box(secondaryPressed),
            E<ContainerButton>().Class(ClassSecondaryBtn).PseudoDisabled().Box(secondaryDisabled),
            E<ContainerButton>().Class(ClassSecondaryBtn).ParentOf(E<Label>()).Font(buttonFont).FontColor(Color.FromHex("#E2E8F0")),

            // Copied feedback state.
            E<ContainerButton>().Class(ClassCopiedBtn).PseudoNormal().Box(copiedNormal),
            E<ContainerButton>().Class(ClassCopiedBtn).PseudoHovered().Box(copiedHover),
            E<ContainerButton>().Class(ClassCopiedBtn).PseudoPressed().Box(copiedPressed),
            E<ContainerButton>().Class(ClassCopiedBtn).ParentOf(E<Label>()).Font(buttonFont).FontColor(CopiedText),

            // Optional disconnect ghost button.
            E<ContainerButton>().Class(ClassDisconnectBtn).PseudoNormal().Box(ghostNormal),
            E<ContainerButton>().Class(ClassDisconnectBtn).PseudoHovered().Box(ghostHover),
            E<ContainerButton>().Class(ClassDisconnectBtn).PseudoPressed().Box(ghostPressed),
            E<ContainerButton>().Class(ClassDisconnectBtn).ParentOf(E<Label>()).Font(smallButtonFont).FontColor(TextMuted),
        });
    }

    private static StyleBoxFlat MakeButtonBox(Color bg, Color border, float borderThickness, float padX, float padY)
    {
        return new StyleBoxFlat
        {
            BackgroundColor = bg,
            BorderColor = border,
            BorderThickness = new Thickness(borderThickness),
            ContentMarginLeftOverride = padX,
            ContentMarginRightOverride = padX,
            ContentMarginTopOverride = padY,
            ContentMarginBottomOverride = padY,
        };
    }
}
