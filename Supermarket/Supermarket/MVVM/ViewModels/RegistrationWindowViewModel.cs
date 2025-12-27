using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Supermarket.MVVM.Models;

namespace Supermarket.MVVM.ViewModels;

public class RegistrationWindowViewModel : BaseViewModel
{
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _phone = string.Empty;

    public RegistrationWindowViewModel()
    {
        RegisterCommand = new RelayCommand(_ => Register());
        GoToLoginCommand = new RelayCommand(_ => GoToLogin());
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

    public string Phone
    {
        get => _phone;
        set
        {
            _phone = value;
            OnPropertyChanged();
        }
    }

    public RelayCommand RegisterCommand { get; }
    public RelayCommand GoToLoginCommand { get; }

    public event Action? RegistrationSuccessful;
    public event Action? LoginRequested;

    private void Register()
    {
        var login = _login.Trim();
        var password = _password;
        var phone = _phone.Trim();

        if (string.IsNullOrWhiteSpace(login) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(phone))
        {
            MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            using var db = new AppDbContext();

            var existingUser = db.Users.FirstOrDefault(u => u.Login == login);
            if (existingUser != null)
            {
                MessageBox.Show("Пользователь с таким логином уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            byte defaultRole = 1;

            var user = new User
            {
                Login = login,
                PhoneNumber = phone,
                PasswordHash = HashPassword(password),
                RoleId = defaultRole
            };

            db.Users.Add(user);
            db.SaveChanges();

            MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            RegistrationSuccessful?.Invoke();
        }
        catch (Exception ex)
        {
            var details = ex.InnerException?.Message ?? ex.Message;
            MessageBox.Show($"Ошибка при сохранении в базу данных:\n{details}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void GoToLogin()
    {
        LoginRequested?.Invoke();
    }

    private static byte[] HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
    }
}




