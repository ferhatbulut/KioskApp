using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace KioskApp
{
    public partial class MainWindow : Window
    {
        private const string KIOSK_PASSWORD = "secret"; // Updated to your secret password
        private bool _allowClose = false;
        private const bool IS_DEVELOPMENT_MODE = false; // Set to true during testing

        private List<WebsiteConfig> _websites = new List<WebsiteConfig>();
        private int _currentIndex = 0;
        private int _defaultDurationSeconds = 10;
        private string _currentAuthorizedUrl = string.Empty;
        private DispatcherTimer? _rotationTimer;

        public class WebsiteConfig
        {
            public string Url { get; set; } = string.Empty;
            public int DurationSeconds { get; set; }
        }

        public class AppConfig
        {
            public int RotationSpeedDefaultSeconds { get; set; }
            public List<WebsiteConfig>? Websites { get; set; }
        }

        public MainWindow()
        {
            InitializeComponent();
            LoadConfigurationFile();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e)
        {
            // 1. Force visual bounds immediately so the framework exposes layout sizes
            if (!IS_DEVELOPMENT_MODE)
            {
                this.Left = 0;
                this.Top = 0;
                this.Width = SystemParameters.PrimaryScreenWidth;
                this.Height = SystemParameters.PrimaryScreenHeight;
                this.Topmost = true;
            }
            else
            {
                this.Width = 1280;
                this.Height = 720;
                this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
                this.Topmost = false; 
            }

            // 2. Safely initialize WebView2 now that layout metrics are locked
            await InitializeKioskAsync();
        }

        private void LoadConfigurationFile()
        {
            string configPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.json");
            try
            {
                if (File.Exists(configPath))
                {
                    string jsonString = File.ReadAllText(configPath);
                    var config = JsonSerializer.Deserialize<AppConfig>(jsonString);
                    if (config != null)
                    {
                        _defaultDurationSeconds = config.RotationSpeedDefaultSeconds > 0 ? config.RotationSpeedDefaultSeconds : 10;
                        _websites = config.Websites ?? new List<WebsiteConfig>();
                    }
                }
            }
            catch { }

            if (_websites.Count == 0)
            {
                _websites.Add(new WebsiteConfig { Url = "https://wikipedia.org", DurationSeconds = _defaultDurationSeconds });
            }
        }

        // --- FIXED: Async safe initialization routine ---
        private async Task InitializeKioskAsync()
        {
            try
            {
                // Force a safe Local AppData folder for the user cache to bypass writing blocks
                string dataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "KioskAppCache");
                
                // CRITICAL FIX: Bypass potential rendering and integrity conflicts caused by active security processes
                var options = new Microsoft.Web.WebView2.Core.CoreWebView2EnvironmentOptions("--disable-features=RendererCodeIntegrity");
                var environment = await Microsoft.Web.WebView2.Core.CoreWebView2Environment.CreateAsync(null, dataFolder, options);
                
                // Explicitly await the Core Engine allocation
                await MyWebView.EnsureCoreWebView2Async(environment);
                
                // Bind settings and routing filters
                MyWebView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                MyWebView.KeyDown += MyWebView_KeyDown;

                // Setup rotation timer engine 
                _rotationTimer = new DispatcherTimer();
                _rotationTimer.Tick += (s, e) => LoadNextSite();
                
                // CRITICAL FIX: Explicitly toggle visibility to force layout synchronization right before navigating
                MyWebView.Visibility = Visibility.Collapsed;
                MyWebView.Visibility = Visibility.Visible;

                // Fire off first web page fetch
                LoadNextSite();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"WebView2 Runtime initialization failed: {ex.Message}\nVerify that the Edge/WebView2 Runtime is installed on this device.", "Hardware Profile Alert", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadNextSite()
        {
            if (_rotationTimer == null || _websites.Count == 0) return;
            
            _rotationTimer.Stop();
            var currentTarget = _websites[_currentIndex];
            
            _currentAuthorizedUrl = currentTarget.Url;
            MyWebView.Source = new Uri(currentTarget.Url);

            int displaySeconds = currentTarget.DurationSeconds > 0 ? currentTarget.DurationSeconds : _defaultDurationSeconds;
            _rotationTimer.Interval = TimeSpan.FromSeconds(displaySeconds);
            _rotationTimer.Start();

            _currentIndex = (_currentIndex + 1) % _websites.Count;
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            // 1. DEVELOPMENT BACKDOOR: Press ESCAPE to exit instantly
            if (IS_DEVELOPMENT_MODE && e.Key == Key.Escape)
            {
                e.Handled = true;
                _allowClose = true;
                Application.Current.Shutdown();
                return;
            }

            if (PasswordOverlay.Visibility == Visibility.Visible && e.Key == Key.Escape)
            {
                e.Handled = true;
                ClosePasswordOverlayAndResume();
                return;
            }

            if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control &&
                (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift &&
                e.Key == Key.Q)
            {
                e.Handled = true; 
                _rotationTimer?.Stop();

                WebViewContainer.Visibility = Visibility.Collapsed;
                PasswordOverlay.Visibility = Visibility.Visible;
                
                TxtPassword.Clear();

                Dispatcher.BeginInvoke(new Action(() => {
                    TxtPassword.Focus();
                    Keyboard.Focus(TxtPassword);
                }), DispatcherPriority.Render);
            }
        }

        // --- KEY INTERCEPTION WITH DEVELOPMENT CLOSING TRICK ---
        private void MyWebView_KeyDown(object sender, KeyEventArgs e)
        {
            // 1. DEVELOPMENT BACKDOOR: Press ESCAPE to exit instantly
            if (IS_DEVELOPMENT_MODE && e.Key == Key.Escape)
            {
                e.Handled = true;
                _allowClose = true;
                Application.Current.Shutdown();
                return;
            }

            // 2. PRODUCTION BACKDOOR: Ctrl + Shift + Q
            if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control &&
                (Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift &&
                e.Key == Key.Q)
            {
                e.Handled = true; 
                _rotationTimer?.Stop();

                PasswordOverlay.Visibility = Visibility.Visible;
                TxtPassword.Clear();

                Dispatcher.BeginInvoke(new Action(() => {
                    TxtPassword.Focus();
                    Keyboard.Focus(TxtPassword);
                }), DispatcherPriority.Render);
            }
        }

        private void ClosePasswordOverlayAndResume()
        {
            PasswordOverlay.Visibility = Visibility.Collapsed;
            WebViewContainer.Visibility = Visibility.Visible;
            _rotationTimer?.Start();
        }

        private void CancelExit_Click(object sender, RoutedEventArgs e)
        {
            ClosePasswordOverlayAndResume();
        }

        private void ProcessPasswordCheck()
        {
            if (TxtPassword.Password == KIOSK_PASSWORD)
            {
                _allowClose = true;
                Application.Current.Shutdown();
            }
            else
            {
                MessageBox.Show("Access Denied: Invalid Security Password.", "Security Alert", MessageBoxButton.OK, MessageBoxImage.Error);
                TxtPassword.Clear();
                TxtPassword.Focus();
            }
        }

        private void SubmitExit_Click(object sender, RoutedEventArgs e)
        {
            ProcessPasswordCheck();
        }

        private void TxtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                e.Handled = true;
                ProcessPasswordCheck();
            }
        }

        private void TxtPassword_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            System.Text.RegularExpressions.Regex regex = new System.Text.RegularExpressions.Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Window_Deactivated(object sender, EventArgs e)
        {
            if (!IS_DEVELOPMENT_MODE && PasswordOverlay.Visibility != Visibility.Visible)
            {
                this.Topmost = false;
                this.Topmost = true;
                this.Activate();
            }
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!_allowClose) e.Cancel = true;
        }
    }
}
