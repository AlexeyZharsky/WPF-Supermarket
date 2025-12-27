using System;
using System.Windows;
using System.Windows.Controls;
using Supermarket.MVVM.Models;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class MainWindow : Window
{
    private readonly MainWindowViewModel _viewModel;

    public MainWindow(User currentUser)
    {
        InitializeComponent();
        
        _viewModel = new MainWindowViewModel(currentUser);
        DataContext = _viewModel;

        // Подписываемся на события ViewModel
        _viewModel.LogoutRequested += OnLogoutRequested;
        _viewModel.OrdersHistoryRequested += OnOrdersHistoryRequested;
        _viewModel.FavoritesRequested += OnFavoritesRequested;
        _viewModel.ProductDetailRequested += OnProductDetailRequested;

        // Обновляем корзину при возврате фокуса на окно
        Activated += (s, e) => _viewModel.OnWindowActivated();

        // Инициализация ComboBox категорий для фильтрации
        Loaded += MainWindow_Loaded;
    }

    private void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (_viewModel == null)
        {
            return;
        }
        
        // Заполняем ComboBox категорий для фильтрации
        // Временно отписываемся от события, чтобы избежать срабатывания при программном изменении
        CategoryFilterComboBox.SelectionChanged -= CategoryFilterComboBox_OnSelectionChanged;
        
        CategoryFilterComboBox.Items.Clear();
        CategoryFilterComboBox.Items.Add(new ComboBoxItem { Content = "Все категории", Tag = "" });
        foreach (var category in _viewModel.FilterCategories)
        {
            CategoryFilterComboBox.Items.Add(new ComboBoxItem { Content = category.Name, Tag = category.CategoryId.ToString() });
        }
        CategoryFilterComboBox.SelectedIndex = 0;
        
        // Возвращаем подписку на событие
        CategoryFilterComboBox.SelectionChanged += CategoryFilterComboBox_OnSelectionChanged;
    }

    private void OnLogoutRequested(User user)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    private void OnOrdersHistoryRequested(User user)
    {
        var ordersWindow = new OrdersHistoryWindow(user);
        ordersWindow.ShowDialog();
    }

    private void OnFavoritesRequested(User user)
    {
        var favoritesWindow = new FavoritesWindow(user);
        favoritesWindow.ShowDialog();
    }

    private void OnProductDetailRequested(Product product, User user)
    {
        var detailWindow = new ProductDetailWindow(product, user);
        var result = detailWindow.ShowDialog();

        // Если товар был удален или изменен, обновляем список
        if (result == true)
        {
            _viewModel.RefreshProducts();
        }
    }


    private void SearchTextBox_OnTextChanged(object sender, TextChangedEventArgs e)
    {
        if (_viewModel == null || sender is not TextBox textBox)
        {
            return;
        }
        
        _viewModel.SearchQuery = textBox.Text.Trim();
    }

    private void CategoryFilterComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_viewModel == null)
        {
            return;
        }
        
        if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem { Tag: string tag })
        {
            if (string.IsNullOrEmpty(tag))
            {
                _viewModel.SelectedCategoryId = null;
            }
            else if (int.TryParse(tag, out var categoryId))
            {
                _viewModel.SelectedCategoryId = categoryId;
            }
        }
    }

    private void SortComboBox_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_viewModel == null)
        {
            return;
        }
        
        if (sender is ComboBox comboBox && comboBox.SelectedItem is ComboBoxItem { Tag: string tag })
        {
            _viewModel.CurrentSort = tag switch
            {
                "PriceAsc" => ViewModels.MainWindowViewModel.SortOption.PriceAsc,
                "PriceDesc" => ViewModels.MainWindowViewModel.SortOption.PriceDesc,
                _ => ViewModels.MainWindowViewModel.SortOption.NameAsc
            };
        }
    }
}
