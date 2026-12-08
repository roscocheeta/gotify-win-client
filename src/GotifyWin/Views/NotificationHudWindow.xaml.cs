using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using Brush = System.Windows.Media.Brush;
using BrushConverter = System.Windows.Media.BrushConverter;
using GotifyWin.Models;
using GotifyWin.Models.Config;
using GotifyWin.Services;

namespace GotifyWin.Views;

public partial class NotificationHudWindow : Window
{
    private Storyboard? _countdownStoryboard;
    private System.Threading.Timer? _fallbackTimer;
    private double _durationMs = 5000.0;
    private DateTime _expiresAtUtc = DateTime.MaxValue;
    private double _remainingDurationMs;
    private bool _isClosing;
    private bool _isPaused;
    private Action<string>? _onUrlOpen;
    private Func<GotifyMessageAction, Task<ActionExecutionResult>>? _onExecuteWebhook;
    private Action<long>? _onMuteApp;
    private Action? _onOpenFeed;
    private GotifyMessage? _message;
    private HudPosition _position = HudPosition.BottomRight;

    public Visibility CountdownBarVisibility => CountdownBar.Visibility;
    public double CountdownScaleX => CountdownScaleTransform.ScaleX;
    public Visibility OpenLinkButtonVisibility => OpenLinkButton.Visibility;
    public Visibility ViewHistoryButtonVisibility => ViewHistoryButton.Visibility;
    public Visibility DismissButtonVisibility => DismissButton.Visibility;
    public Visibility ActionsGridVisibility => ActionsGrid.Visibility;
    public bool IsExpired => DateTime.UtcNow >= _expiresAtUtc;
    public bool IsClosing => _isClosing;

    public double MeasureHeight(double availableWidth = 380.0)
    {
        if (ActualHeight > 50.0)
        {
            return ActualHeight;
        }

        RootContainer.Measure(new System.Windows.Size(availableWidth, double.PositiveInfinity));
        return RootContainer.DesiredSize.Height;
    }

    public NotificationHudWindow()
    {
        InitializeComponent();

        MouseEnter += (s, e) =>
        {
            if (!_isClosing)
            {
                _isPaused = true;
                _remainingDurationMs = Math.Max(0, (_expiresAtUtc - DateTime.UtcNow).TotalMilliseconds);
                try
                {
                    _fallbackTimer?.Change(Timeout.Infinite, Timeout.Infinite);
                }
                catch (ObjectDisposedException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Fallback timer pause error: {ex.Message}");
                }

                if (_countdownStoryboard != null)
                {
                    try
                    {
                        _countdownStoryboard.Pause(this);
                    }
                    catch (InvalidOperationException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Storyboard pause ignored: {ex.Message}");
                    }
                }
            }
        };

        MouseLeave += (s, e) =>
        {
            if (!_isClosing && _isPaused)
            {
                _isPaused = false;
                if (_remainingDurationMs <= 0)
                {
                    CloseWithAnimation();
                    return;
                }

                _expiresAtUtc = DateTime.UtcNow.AddMilliseconds(_remainingDurationMs);

                if (_countdownStoryboard != null)
                {
                    try
                    {
                        _countdownStoryboard.Resume(this);
                    }
                    catch (InvalidOperationException ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Storyboard resume ignored: {ex.Message}");
                    }
                }

                ArmFallbackTimer(_remainingDurationMs + 200);
            }
        };

        Loaded += NotificationHudWindow_Loaded;
    }

    private void NotificationHudWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (double.IsNaN(Left))
        {
            PositionWindow(_position);
        }

        var fadeIn = new DoubleAnimation(0.0, 1.0, TimeSpan.FromMilliseconds(200))
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
        };
        RootContainer.BeginAnimation(OpacityProperty, fadeIn);

        StartCountdownAnimation();
    }

    private void StartCountdownAnimation()
    {
        _expiresAtUtc = DateTime.UtcNow.AddMilliseconds(_durationMs);

        _countdownStoryboard = new Storyboard();

        var anim = new DoubleAnimation
        {
            From = 1.0,
            To = 0.0,
            Duration = new Duration(TimeSpan.FromMilliseconds(_durationMs)),
            FillBehavior = FillBehavior.HoldEnd
        };

        Storyboard.SetTarget(anim, CountdownBar);
        Storyboard.SetTargetProperty(anim, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)"));

        _countdownStoryboard.Children.Add(anim);
        _countdownStoryboard.Completed += (s, e) =>
        {
            if (!_isClosing && !_isPaused)
            {
                CloseWithAnimation();
            }
        };

        _countdownStoryboard.Begin(this, isControllable: true);

        // Fallback timer: thread-pool timer guarantees dismissal even if DirectX/DWM composition suspends during lock
        ArmFallbackTimer(_durationMs + 200);
    }

    private void ArmFallbackTimer(double delayMs)
    {
        try
        {
            _fallbackTimer?.Dispose();
            var safeDelay = Math.Max(50, (int)Math.Ceiling(delayMs));
            _fallbackTimer = new System.Threading.Timer(_ =>
            {
                UiDispatcher.RunOnUI(() =>
                {
                    if (!_isClosing && !_isPaused && DateTime.UtcNow >= _expiresAtUtc)
                    {
                        CloseWithAnimation();
                    }
                });
            }, null, safeDelay, Timeout.Infinite);
        }
        catch (Exception ex) when (ex is ObjectDisposedException or ArgumentOutOfRangeException)
        {
            System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Fallback timer configuration failed: {ex.Message}");
        }
    }

    public void CheckExpiration()
    {
        if (_isClosing) return;

        if (DateTime.UtcNow >= _expiresAtUtc)
        {
            CloseWithAnimation();
            return;
        }

        if (!_isPaused && _countdownStoryboard != null)
        {
            var remainingMs = (_expiresAtUtc - DateTime.UtcNow).TotalMilliseconds;
            if (remainingMs > 0 && remainingMs <= _durationMs)
            {
                ArmFallbackTimer(remainingMs + 200);

                double currentFraction = Math.Clamp(remainingMs / _durationMs, 0.0, 1.0);
                try
                {
                    _countdownStoryboard.Stop(this);
                }
                catch (InvalidOperationException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Storyboard stop ignored: {ex.Message}");
                }

                _countdownStoryboard = new Storyboard();
                var anim = new DoubleAnimation
                {
                    From = currentFraction,
                    To = 0.0,
                    Duration = new Duration(TimeSpan.FromMilliseconds(remainingMs)),
                    FillBehavior = FillBehavior.HoldEnd
                };

                Storyboard.SetTarget(anim, CountdownBar);
                Storyboard.SetTargetProperty(anim, new PropertyPath("(UIElement.RenderTransform).(ScaleTransform.ScaleX)"));

                _countdownStoryboard.Children.Add(anim);
                _countdownStoryboard.Completed += (s, e) =>
                {
                    if (!_isClosing && !_isPaused)
                    {
                        CloseWithAnimation();
                    }
                };

                _countdownStoryboard.Begin(this, isControllable: true);
            }
        }
    }

    private async Task LoadNotificationImageAsync(string url)
    {
        try
        {
            var bitmap = await GotifyWin.Services.SecureImageLoader.LoadAsync(url);
            if (bitmap != null && !_isClosing)
            {
                NotificationImage.Source = bitmap;
                NotificationImageBorder.Visibility = Visibility.Visible;
            }
        }
        catch (Exception ex) when (ex is System.Net.Http.HttpRequestException or IOException or NotSupportedException)
        {
            System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Image load error: {ex.Message}");
        }
    }

    public void Setup(
        GotifyMessage message,
        PresentationSettings settings,
        Action<string>? onUrlOpen,
        Func<GotifyMessageAction, Task<ActionExecutionResult>>? onExecuteWebhook = null,
        Action<long>? onMuteApp = null,
        Action? onOpenFeed = null)
    {
        _message = message;
        _onUrlOpen = onUrlOpen;
        _onExecuteWebhook = onExecuteWebhook;
        _onMuteApp = onMuteApp;
        _onOpenFeed = onOpenFeed;
        _position = settings.Position;

        AppNameTextBlock.Text = message.DisplayAppName;
        TimeTextBlock.Text = message.RelativeTime;
        TitleTextBlock.Text = message.DisplayTitle;
        MessageTextBlock.Text = message.Message;

        PriorityText.Text = message.PriorityDisplay;
        try
        {
            var priorityBrush = new BrushConverter().ConvertFromString(message.PriorityColor) as Brush;
            if (priorityBrush != null)
            {
                PriorityBadge.Background = priorityBrush;
                CountdownBar.Background = priorityBrush;
            }

            var textBrush = new BrushConverter().ConvertFromString(message.PriorityTextColor) as Brush;
            if (textBrush != null)
            {
                PriorityText.Foreground = textBrush;
            }
        }
        catch (FormatException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Priority brush parse error: {ex.Message}");
        }

        // Load Icon
        if (!string.IsNullOrWhiteSpace(message.ApplicationIconPath) && File.Exists(message.ApplicationIconPath))
        {
            try
            {
                var bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(message.ApplicationIconPath, UriKind.Absolute);
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.EndInit();
                bitmap.Freeze();
                AppIconImage.Source = bitmap;
            }
            catch (Exception ex) when (ex is UriFormatException or IOException or NotSupportedException)
            {
                System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Icon load error: {ex.Message}");
            }
        }
        else
        {
            try
            {
                var bitmap = new BitmapImage(new Uri("pack://application:,,,/Assets/app-32.png"));
                bitmap.Freeze();
                AppIconImage.Source = bitmap;
            }
            catch (Exception ex) when (ex is UriFormatException or IOException or NotSupportedException)
            {
                System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Default icon load error: {ex.Message}");
            }
        }

        // Load Notification Image (Thumbnail) - secure, origin-restricted, async (never blocks UI)
        if (message.HasImage && GotifyWin.Services.SecureImageLoader.IsAllowed(message.ImageUrl))
        {
            var imageUrl = message.ImageUrl;
            _ = LoadNotificationImageAsync(imageUrl!);
        }

        // Action Link, Interactive Extras Actions & Dismiss Button
        DynamicActionsPanel.Children.Clear();
        var buttonStyle = TryFindResource("HudActionButton") as Style;
        foreach (var action in message.MessageActions)
        {
            var btn = new System.Windows.Controls.Button
            {
                Content = action.DisplayLabel,
                ToolTip = action.ActionTooltip,
                Margin = new Thickness(0, 4, 8, 0),
                Style = buttonStyle
            };
            btn.Click += async (s, e) => await HandleInteractiveActionAsync(btn, action);
            DynamicActionsPanel.Children.Add(btn);
        }

        if (message.HasClickUrl)
        {
            OpenLinkButton.Visibility = Visibility.Visible;
            OpenLinkButton.Content = message.ClickUrlButtonText;
            OpenLinkButton.ToolTip = message.ClickUrl;
        }
        else
        {
            OpenLinkButton.Visibility = Visibility.Collapsed;
        }

        MuteAppButton.Visibility = (_onMuteApp != null && message.AppId > 0)
            ? Visibility.Visible
            : Visibility.Collapsed;

        bool canOpenHistory = message.OpensMessageHistoryOnClick && _onOpenFeed != null;
        ViewHistoryButton.Visibility = canOpenHistory ? Visibility.Visible : Visibility.Collapsed;
        ContentAreaGrid.Cursor = canOpenHistory ? System.Windows.Input.Cursors.Hand : System.Windows.Input.Cursors.Arrow;

        ActionsGrid.Visibility = Visibility.Visible;

        // Countdown Progress Bar visibility
        CountdownBar.Visibility = settings.ShowCountdownBar ? Visibility.Visible : Visibility.Collapsed;

        // Display Duration
        _durationMs = Math.Max(2.0, settings.DisplayDurationSeconds) * 1000.0;
    }

    private void PositionWindow(HudPosition position)
    {
        var workArea = SystemParameters.WorkArea;
        var margin = 20.0;

        Width = 380;
        var height = MeasureHeight(Width);

        double left = workArea.Right - Width - margin;
        double top = workArea.Bottom - height - margin;

        switch (position)
        {
            case HudPosition.TopLeft:
                left = workArea.Left + margin;
                top = workArea.Top + margin;
                break;
            case HudPosition.BottomLeft:
                left = workArea.Left + margin;
                top = workArea.Bottom - height - margin;
                break;
            case HudPosition.BottomRight:
                left = workArea.Right - Width - margin;
                top = workArea.Bottom - height - margin;
                break;
            case HudPosition.TopRight:
                left = workArea.Right - Width - margin;
                top = workArea.Top + margin;
                break;
            case HudPosition.TopCenter:
                left = workArea.Left + (workArea.Width - Width) / 2.0;
                top = workArea.Top + margin;
                break;
            case HudPosition.BottomCenter:
                left = workArea.Left + (workArea.Width - Width) / 2.0;
                top = workArea.Bottom - height - margin;
                break;
        }

        Left = left;
        Top = top;
    }

    public void CloseWithAnimation()
    {
        if (_isClosing) return;
        _isClosing = true;

        try
        {
            _fallbackTimer?.Dispose();
            _fallbackTimer = null;
            _countdownStoryboard?.Stop(this);
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] Close cleanup error: {ex.Message}");
        }

        bool closed = false;
        void SafeClose()
        {
            if (closed) return;
            closed = true;
            try
            {
                Close();
            }
            catch (InvalidOperationException ex)
            {
                System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] SafeClose error: {ex.Message}");
            }
        }

        var fadeOut = new DoubleAnimation(1.0, 0.0, TimeSpan.FromMilliseconds(200))
        {
            EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn }
        };

        fadeOut.Completed += (s, e) => SafeClose();

        RootContainer.BeginAnimation(OpacityProperty, fadeOut);

        // Safety fallback: if WPF composition engine is suspended (e.g. workstation lock),
        // ensure Close() is still guaranteed to execute.
        _ = Task.Delay(350).ContinueWith(_ =>
        {
            UiDispatcher.RunOnUI(SafeClose);
        });
    }

    protected override void OnClosed(EventArgs e)
    {
        try
        {
            _fallbackTimer?.Dispose();
            _fallbackTimer = null;
            _countdownStoryboard?.Stop(this);
            _countdownStoryboard = null;
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[NotificationHudWindow] OnClosed teardown error: {ex.Message}");
        }
        base.OnClosed(e);
    }

    private async Task HandleInteractiveActionAsync(System.Windows.Controls.Button btn, GotifyMessageAction action)
    {
        if (action.Type == GotifyActionType.View)
        {
            _onUrlOpen?.Invoke(action.Url);
            if (action.Clear)
            {
                CloseWithAnimation();
            }
            return;
        }

        if (_onExecuteWebhook == null) return;

        btn.IsEnabled = false;
        btn.Content = "⏳ Sending...";
        var result = await _onExecuteWebhook(action);
        if (_isClosing) return;

        btn.Content = result.Success ? "✓ Sent" : $"✕ {result.Message}";
        if (result.Success && action.Clear)
        {
            await Task.Delay(700);
            UiDispatcher.RunOnUI(CloseWithAnimation);
        }
        else
        {
            await Task.Delay(1800);
            if (IsVisible)
            {
                btn.Content = action.DisplayLabel;
                btn.IsEnabled = true;
            }
        }
    }

    private void ViewHistoryButton_Click(object sender, RoutedEventArgs e)
    {
        _onOpenFeed?.Invoke();
        CloseWithAnimation();
    }

    private void ContentAreaGrid_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_message?.OpensMessageHistoryOnClick == true && _onOpenFeed != null)
        {
            _onOpenFeed();
            CloseWithAnimation();
        }
    }

    private void MuteAppButton_Click(object sender, RoutedEventArgs e)
    {
        if (_message != null && _message.AppId > 0)
        {
            _onMuteApp?.Invoke(_message.AppId);
        }
        CloseWithAnimation();
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        CloseWithAnimation();
    }

    private void OpenLinkButton_Click(object sender, RoutedEventArgs e)
    {
        if (_message?.ClickUrl != null)
        {
            _onUrlOpen?.Invoke(_message.ClickUrl);
        }
        CloseWithAnimation();
    }
}
