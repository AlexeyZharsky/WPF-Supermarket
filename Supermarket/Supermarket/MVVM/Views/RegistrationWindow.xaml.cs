using System.Windows;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class RegistrationWindow : Window
{
    private readonly RegistrationWindowViewModel _viewModel;

    public RegistrationWindow()
    {
        InitializeComponent();
        
        _viewModel = new RegistrationWindowViewModel();
        DataContext = _viewModel;

        _viewModel.RegistrationSuccessful += OnRegistrationSuccessful;
        _viewModel.LoginRequested += OnLoginRequested;
        
        PasswordBox.PasswordChanged += PasswordBox_PasswordChanged;
    }

    private void OnRegistrationSuccessful()
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    private void OnLoginRequested()
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    private void PasswordBox_PasswordChanged(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is System.Windows.Controls.PasswordBox passwordBox)
        {
            _viewModel.Password = passwordBox.Password;
        }
    }
}
