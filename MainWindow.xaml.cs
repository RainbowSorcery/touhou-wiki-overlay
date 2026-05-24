using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using Microsoft.Web.WebView2.Core;

namespace TouhouWikiOverlay;

public partial class MainWindow : Window
{
    private const string HomeUrl = "https://izakaya.cc/";
    private const string RareGuestsUrl = "https://izakaya.cc/customer-rare";
    private const string NormalGuestsUrl = "https://izakaya.cc/customer-normal";
    private const string RecipesUrl = "https://izakaya.cc/recipes";
    private const string DrinksUrl = "https://izakaya.cc/beverages";
    private const string IngredientsUrl = "https://izakaya.cc/ingredients";
    private const string CookersUrl = "https://izakaya.cc/cookers";
    private const string OrnamentsUrl = "https://izakaya.cc/ornaments";
    private const string ClothesUrl = "https://izakaya.cc/clothes";
    private const string PartnersUrl = "https://izakaya.cc/partners";
    private const string CurrenciesUrl = "https://izakaya.cc/currencies";

    private const int HotkeyToggleWindow = 100;
    private const int HotkeyOpacity = 102;
    private const int ModifierNoRepeat = 0x4000;
    private const int WmHotkey = 0x0312;

    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoMove = 0x0002;
    private const uint SwpNoActivate = 0x0010;

    private static readonly IntPtr HwndTopmost = new(-1);

    private readonly double[] _opacitySteps = [1.0, 0.9, 0.8, 0.7];
    private HwndSource? _source;
    private bool _hotkeysRegistered;
    private int _opacityStepIndex = 1;

    public MainWindow()
    {
        InitializeComponent();
        Opacity = OpacitySlider.Value;
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await InitializeWebViewAsync();
        UpdateOverlayState();
    }

    private async Task InitializeWebViewAsync()
    {
        try
        {
            StatusText.Text = "正在初始化 WebView2...";

            var userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TouhouWikiOverlay",
                "WebView2");

            var environment = await CoreWebView2Environment.CreateAsync(null, userDataFolder);
            await WikiWebView.EnsureCoreWebView2Async(environment);

            WikiWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = true;
            WikiWebView.CoreWebView2.Settings.AreDevToolsEnabled = true;
            WikiWebView.CoreWebView2.Settings.IsStatusBarEnabled = false;
            WikiWebView.CoreWebView2.Navigate(HomeUrl);
        }
        catch (Exception ex)
        {
            StatusText.Text = "WebView2 初始化失败，请确认已安装 Microsoft Edge WebView2 Runtime。";
            MessageBox.Show(
                this,
                $"WebView2 初始化失败：{ex.Message}\n\n请安装或修复 Microsoft Edge WebView2 Runtime 后重试。",
                "夜雀 Wiki Overlay",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void Window_SourceInitialized(object? sender, EventArgs e)
    {
        var handle = new WindowInteropHelper(this).Handle;
        _source = HwndSource.FromHwnd(handle);
        _source?.AddHook(WndProc);
        RegisterHotkeys(handle);
    }

    private void Window_Closing(object? sender, CancelEventArgs e)
    {
        var handle = new WindowInteropHelper(this).Handle;
        if (_hotkeysRegistered)
        {
            UnregisterHotKey(handle, HotkeyToggleWindow);
            UnregisterHotKey(handle, HotkeyOpacity);
        }

        _source?.RemoveHook(WndProc);
    }

    private void RegisterHotkeys(IntPtr handle)
    {
        var f8 = KeyInterop.VirtualKeyFromKey(Key.F8);
        var f10 = KeyInterop.VirtualKeyFromKey(Key.F10);

        var ok =
            RegisterHotKey(handle, HotkeyToggleWindow, ModifierNoRepeat, f8) &&
            RegisterHotKey(handle, HotkeyOpacity, ModifierNoRepeat, f10);

        _hotkeysRegistered = ok;
        StatusText.Text = ok
            ? "热键已启用：F8 显示/隐藏，F10 透明度。"
            : "热键注册失败，可能被其他软件占用。";
    }

    private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg != WmHotkey)
        {
            return IntPtr.Zero;
        }

        switch (wParam.ToInt32())
        {
            case HotkeyToggleWindow:
                ToggleWindowVisibility();
                handled = true;
                break;
            case HotkeyOpacity:
                CycleOpacity();
                handled = true;
                break;
        }

        return IntPtr.Zero;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ClickCount == 2)
        {
            WindowState = WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            return;
        }

        DragMove();
    }

    private void HideButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }

    private void PinButton_Click(object sender, RoutedEventArgs e)
    {
        Topmost = !Topmost;
        UpdateOverlayState();
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(HomeUrl);
    }

    private void RareGuestsButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(RareGuestsUrl);
    }

    private void NormalGuestsButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(NormalGuestsUrl);
    }

    private void RecipesButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(RecipesUrl);
    }

    private void DrinksButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(DrinksUrl);
    }

    private void IngredientsButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(IngredientsUrl);
    }

    private void CookersButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(CookersUrl);
    }

    private void OrnamentsButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(OrnamentsUrl);
    }

    private void ClothesButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(ClothesUrl);
    }

    private void PartnersButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(PartnersUrl);
    }

    private void CurrenciesButton_Click(object sender, RoutedEventArgs e)
    {
        Navigate(CurrenciesUrl);
    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        if (WikiWebView.CoreWebView2?.CanGoBack == true)
        {
            WikiWebView.CoreWebView2.GoBack();
        }
    }

    private void RefreshButton_Click(object sender, RoutedEventArgs e)
    {
        if (WikiWebView.CoreWebView2 is not null)
        {
            WikiWebView.CoreWebView2.Reload();
        }
    }

    private void OpacitySlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsInitialized)
        {
            return;
        }

        Opacity = e.NewValue;
        OpacityValueText.Text = $"{Math.Round(e.NewValue * 100):0}%";
    }

    private void WikiWebView_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        StatusText.Text = "正在打开 Wiki...";
    }

    private void WikiWebView_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        StatusText.Text = e.IsSuccess
            ? "置顶中 · 建议游戏使用无边框窗口化。"
            : $"页面加载失败：{e.WebErrorStatus}";
    }

    private void Navigate(string url)
    {
        if (WikiWebView.CoreWebView2 is not null)
        {
            WikiWebView.CoreWebView2.Navigate(url);
            return;
        }

        WikiWebView.Source = new Uri(url);
    }

    private void ToggleWindowVisibility()
    {
        if (IsVisible)
        {
            Hide();
            return;
        }

        Show();
        WindowState = WindowState.Normal;
        BringToFront();
    }

    private void CycleOpacity()
    {
        _opacityStepIndex = (_opacityStepIndex + 1) % _opacitySteps.Length;
        OpacitySlider.Value = _opacitySteps[_opacityStepIndex];
    }

    private void UpdateOverlayState()
    {
        PinButton.Content = Topmost ? "置顶" : "普通";
    }

    private void BringToFront()
    {
        Topmost = true;
        Activate();

        var handle = new WindowInteropHelper(this).Handle;
        SetWindowPos(handle, HwndTopmost, 0, 0, 0, 0, SwpNoMove | SwpNoSize | SwpNoActivate);
    }

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int x,
        int y,
        int cx,
        int cy,
        uint uFlags);
}
