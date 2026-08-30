using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Input;
using Microsoft.Web.WebView2.Core;

namespace TraumsymboleDesktop;

public partial class MainWindow : Window
{
    private const string AppHost = "traumsymbole.local";
    private const string AppUrl = $"https://{AppHost}/TRAUMSYMBOLE.html";
    private bool _isReady;

    public MainWindow()
    {
        InitializeComponent();
    }

    private async void Window_Loaded(object sender, RoutedEventArgs e)
    {
        await InitializeBrowserAsync();
    }

    private async Task InitializeBrowserAsync()
    {
        string webRoot = Path.Combine(AppContext.BaseDirectory, "wwwroot");
        string indexPath = Path.Combine(webRoot, "TRAUMSYMBOLE.html");
        string dataPath = Path.Combine(webRoot, "data", "traumsymbole.json");

        if (!File.Exists(indexPath) || !File.Exists(dataPath))
        {
            ShowError(
                "Programmdateien fehlen",
                "Die lokalen Lexikondateien wurden nicht gefunden. Bitte die Anwendung vollständig aus dem Veröffentlichungsordner starten.");
            return;
        }

        try
        {
            string userDataFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "TraumsymboleDesktop",
                "WebView2");

            CoreWebView2Environment environment = await CoreWebView2Environment.CreateAsync(
                userDataFolder: userDataFolder);
            await Browser.EnsureCoreWebView2Async(environment);

            Browser.CoreWebView2.SetVirtualHostNameToFolderMapping(
                AppHost,
                webRoot,
                CoreWebView2HostResourceAccessKind.DenyCors);

            Browser.CoreWebView2.Settings.AreDevToolsEnabled = false;
            Browser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            Browser.CoreWebView2.Settings.IsStatusBarEnabled = false;
            Browser.CoreWebView2.Settings.IsZoomControlEnabled = true;

            Browser.CoreWebView2.NavigationCompleted += Browser_NavigationCompleted;
            Browser.CoreWebView2.NavigationStarting += Browser_NavigationStarting;
            Browser.CoreWebView2.NewWindowRequested += Browser_NewWindowRequested;
            Browser.Source = new Uri(AppUrl);
        }
        catch (Exception ex)
        {
            ShowError(
                "Die Anwendung konnte nicht gestartet werden",
                $"WebView2 ist auf diesem Windows-System nicht verfügbar oder konnte nicht initialisiert werden.\n\n{ex.Message}");
        }
    }

    private void Browser_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        if (e.IsSuccess)
        {
            _isReady = true;
            StatusOverlay.Visibility = Visibility.Collapsed;
            return;
        }

        ShowError(
            "Das Offline-Lexikon konnte nicht geladen werden",
            $"WebView2 meldet den Fehler: {e.WebErrorStatus}");
    }

    private void Browser_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        if (Uri.TryCreate(e.Uri, UriKind.Absolute, out Uri? uri) &&
            uri.Host.Equals(AppHost, StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        e.Cancel = true;
        OpenExternalAddress(e.Uri);
    }

    private void Browser_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        e.Handled = true;
        OpenExternalAddress(e.Uri);
    }

    private static void OpenExternalAddress(string address)
    {
        if (!Uri.TryCreate(address, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            return;
        }

        Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true });
    }

    private async void BackButton_Click(object sender, RoutedEventArgs e)
    {
        await NavigateBackAsync();
    }

    private async Task NavigateBackAsync()
    {
        if (!_isReady)
        {
            return;
        }

        string handled = await Browser.ExecuteScriptAsync("""
            (() => {
              const backButton = document.getElementById('backbtn');
              if (backButton && backButton.offsetParent !== null) {
                backButton.click();
                return true;
              }
              return false;
            })();
            """);

        if (handled != "true" && Browser.CanGoBack)
        {
            Browser.GoBack();
        }
    }

    private async void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        await GoHomeAsync();
    }

    private async Task GoHomeAsync()
    {
        if (!_isReady)
        {
            return;
        }

        await Browser.ExecuteScriptAsync("""
            (() => {
              const input = document.getElementById('q');
              if (!input) return;
              input.value = '';
              input.dispatchEvent(new Event('input', { bubbles: true }));
              input.focus();
            })();
            """);
    }

    private void ReloadButton_Click(object sender, RoutedEventArgs e)
    {
        Browser.CoreWebView2?.Reload();
    }

    private async void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.F5)
        {
            Browser.CoreWebView2?.Reload();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.Left && Keyboard.Modifiers.HasFlag(ModifierKeys.Alt))
        {
            await NavigateBackAsync();
            e.Handled = true;
            return;
        }

        if (e.Key == Key.F && Keyboard.Modifiers.HasFlag(ModifierKeys.Control) && _isReady)
        {
            await Browser.ExecuteScriptAsync("document.getElementById('q')?.focus();");
            e.Handled = true;
        }
    }

    private void ShowError(string title, string details)
    {
        _isReady = false;
        StatusTitle.Text = title;
        StatusDetails.Text = details;
        StatusOverlay.Visibility = Visibility.Visible;
    }
}
