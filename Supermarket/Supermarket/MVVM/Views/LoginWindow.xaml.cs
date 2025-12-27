using System.Windows;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class LoginWindow : Window
{
    private readonly LoginWindowViewModel _viewModel;

    public LoginWindow()
    {
        InitializeComponent();
        
        _viewModel = new LoginWindowViewModel();
        DataContext = _viewModel;

        // Подписываемся на события ViewModel
        _viewModel.LoginSuccessful += OnLoginSuccessful;
        _viewModel.RegistrationRequested += OnRegistrationRequested;
    }

    private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.PasswordBox passwordBox)
        {
            _viewModel.Password = passwordBox.Password;
        }
    }

    private void OnLoginSuccessful(Models.User user)
    {
        var mainWindow = new MainWindow(user);
        mainWindow.Show();
        Close();
    }

    private void OnRegistrationRequested()
    {
        var registrationWindow = new RegistrationWindow();
        registrationWindow.Show();
        Close();
    }
}
