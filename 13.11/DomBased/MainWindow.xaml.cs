using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace DomBased
{
    public partial class MainWindow : Window
    {
        private DispatcherTimer attackTimer;
        private DispatcherTimer progressTimer;
        private int attackProgressValue = 0;
        private bool isAttackRunning = false;

        public MainWindow()
        {
            InitializeComponent();

            // Инициализация таймеров
            InitializeTimers();
            this.Loaded += MainWindow_Loaded;
        }

        private void InitializeTimers()
        {
            attackTimer = new DispatcherTimer();
            attackTimer.Interval = TimeSpan.FromSeconds(2);
            attackTimer.Tick += AttackTimer_Tick;

            progressTimer = new DispatcherTimer();
            progressTimer.Interval = TimeSpan.FromMilliseconds(50);
            progressTimer.Tick += ProgressTimer_Tick;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // Инициализация начального состояния
            ProtectionStatusText.Text = "Статус защиты: Неактивен";
            AttackProgress.Value = 0;
        }

        // Демонстрация innerHTML
        private void StartInnerHtmlDemo(object sender, RoutedEventArgs e)
        {
            var animation = (Storyboard)FindResource("XssAttackAnimation");
            animation.Begin(InnerHtmlDemoArea);

            var textBlock = (TextBlock)InnerHtmlDemoArea.Child;
            textBlock.Text = "⚠️ XSS через innerHTML: <script>alert('XSS')</script>";
            textBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(157, 111, 207));
        }

        private void StopDemo(object sender, RoutedEventArgs e)
        {
            var textBlock = (TextBlock)InnerHtmlDemoArea.Child;
            textBlock.Text = "Демонстрация остановлена";
            textBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(93, 78, 117));
        }

        private void ResetDemo(object sender, RoutedEventArgs e)
        {
            var textBlock = (TextBlock)InnerHtmlDemoArea.Child;
            textBlock.Text = "Область для демонстрации innerHTML атаки...";
            textBlock.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(93, 78, 117));
        }

        // Демонстрация XSS атаки
        private void StartXssAttack(object sender, RoutedEventArgs e)
        {
            if (!isAttackRunning)
            {
                isAttackRunning = true;
                attackTimer.Start();
                progressTimer.Start();
                XssDemoText.Text = "🚨 XSS атака запущена!";
                XssDemoText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(157, 111, 207));
            }
        }

        private void StopXssAttack(object sender, RoutedEventArgs e)
        {
            isAttackRunning = false;
            attackTimer.Stop();
            progressTimer.Stop();
            XssDemoText.Text = "✅ Атака остановлена";
            XssDemoText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(139, 95, 191));
        }

        private void EnableProtection(object sender, RoutedEventArgs e)
        {
            var animation = (Storyboard)FindResource("ProtectionSuccessAnimation");
            animation.Begin(XssDemoArea);

            XssDemoText.Text = "🛡️ Защита активирована! XSS заблокирован";
            XssDemoText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(122, 91, 166));

            isAttackRunning = false;
            attackTimer.Stop();
            progressTimer.Stop();
            AttackProgress.Value = 0;
        }

        private void AttackTimer_Tick(object sender, EventArgs e)
        {
            // Смена текста для демонстрации разных векторов атаки
            string[] attackVectors = {
                "🚨 eval('alert(1)') выполнен!",
                "⚠️ document.write('<script>...</script>')",
                "🎯 location.href = 'javascript:alert(1)'",
                "💥 innerHTML = '<img src=x onerror=alert(1)>'"
            };

            Random rnd = new Random();
            XssDemoText.Text = attackVectors[rnd.Next(attackVectors.Length)];
        }

        private void ProgressTimer_Tick(object sender, EventArgs e)
        {
            if (attackProgressValue < 100)
            {
                attackProgressValue += 2;
                AttackProgress.Value = attackProgressValue;
            }
            else
            {
                attackProgressValue = 0;
            }
        }

        // Тестирование механизмов защиты
        private void TestCSP(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Content Security Policy тестируется...\n\nПолитика: script-src 'self'\nРезультат: Блокировка внешних скриптов", "CSP Тест", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void TestTrustedTypes(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Trusted Types тестируются...\n\nПолитика: require-trusted-types-for 'script'\nРезультат: Блокировка недоверенного HTML", "Trusted Types Тест", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void StartBypassDemo(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Демонстрация обхода защиты...\n\nИспользование: new Function('alert(1)')\nРезультат: Код выполнен несмотря на защиту", "Обход защиты", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        private void StopBypassDemo(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Демонстрация обхода остановлена", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Симуляция внедрения защиты
        private void EnableCSP(object sender, RoutedEventArgs e)
        {
            ProtectionStatusText.Text = "🛡️ Статус защиты: CSP активирован";
            ProtectionStatus.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 247, 197));

            var animation = (Storyboard)FindResource("ProtectionSuccessAnimation");
            animation.Begin(ProtectionStatus);
        }

        private void EnableTrustedTypes(object sender, RoutedEventArgs e)
        {
            ProtectionStatusText.Text = "🔒 Статус защиты: Trusted Types активированы";
            ProtectionStatus.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(200, 247, 197));

            var animation = (Storyboard)FindResource("ProtectionSuccessAnimation");
            animation.Begin(ProtectionStatus);
        }

        private void ResetProtection(object sender, RoutedEventArgs e)
        {
            ProtectionStatusText.Text = "⚠️ Статус защиты: Неактивен";
            ProtectionStatus.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(255, 255, 255));
        }
    }
}