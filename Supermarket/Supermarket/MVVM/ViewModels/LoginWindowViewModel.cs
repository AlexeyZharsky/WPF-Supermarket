using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Supermarket.MVVM.Models;

namespace Supermarket.MVVM.ViewModels;

public class LoginWindowViewModel : BaseViewModel
{
    private string _login = string.Empty;
    private string _password = string.Empty;

    public LoginWindowViewModel()
    {
        LoginCommand = new RelayCommand(_ => DoLogin());
        OpenRegistrationCommand = new RelayCommand(_ => OpenRegistration());
    }

    public string Login
    {
        get => _login;
        set
        {
            _login = value;
            OnPropertyChanged();
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            _password = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand LoginCommand { get; }
    public RelayCommand OpenRegistrationCommand { get; }

    public event Action<User>? LoginSuccessful;
    public event Action? RegistrationRequested;

    private void DoLogin()
    {
        var login = _login.Trim();
        var password = _password;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Введите логин и пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            using var db = new AppDbContext();

            var user = db.Users.FirstOrDefault(u => u.Login == login);
            if (user == null)
            {
                MessageBox.Show("Пользователь с таким логином не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var passwordHash = HashPassword(password);
            if (!passwordHash.SequenceEqual(user.PasswordHash))
            {
                MessageBox.Show("Неверный пароль.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            LoginSuccessful?.Invoke(user);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при обращении к базе данных:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenRegistration()
    {
        RegistrationRequested?.Invoke();
    }

    private static byte[] HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    }
}




