using System.Windows;
using Supermarket.MVVM.Views;

namespace Supermarket
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Указываем ShutdownMode
            //this.ShutdownMode = ShutdownMode.OnMainWindowClose;

            // Создаем и показываем стартовое окно
            var loginWindow = new LoginWindow();
            loginWindow.Show();

            // Устанавливаем его как главное окно приложения
            //this.MainWindow = loginWindow;
        }
    }
}
