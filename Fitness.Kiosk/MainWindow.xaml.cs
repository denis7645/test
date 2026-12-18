using System.Windows;

namespace Fitness_Kiosk
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            InitializeAsync();
        }

        private async void InitializeAsync()
        {
            // 1. Инициализируем движок WebView2 (браузер Chromium внутри нашего окна)
            await webView.EnsureCoreWebView2Async(null);

            // 2. Отключаем меню разработчика и контекстное меню (для безопасности киоска)
            webView.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
            webView.CoreWebView2.Settings.AreDevToolsEnabled = false;

            // 3. Загружаем нашу страницу. 
            // ВАЖНО: Укажите здесь порт, на котором запускается ваш сервер
            webView.CoreWebView2.Navigate("http://localhost:8087/");
        }
    }
}