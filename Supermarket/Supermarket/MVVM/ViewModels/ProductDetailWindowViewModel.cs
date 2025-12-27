using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using Supermarket.MVVM.Models;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.ViewModels;

public class ProductDetailWindowViewModel : BaseViewModel
{
    private readonly User _currentUser;
    private readonly bool _isAdmin;
    private Product _product;
    private bool _isFavorite;
    private bool _isReadOnly = true;
    private string _productName = string.Empty;
    private string _price = string.Empty;
    private string _stockQty = string.Empty;
    private string _description = string.Empty;
    private string _imagePath = string.Empty;
    private Category? _selectedCategory;

    public ProductDetailWindowViewModel(Product product, User currentUser)
    {
        _currentUser = currentUser;
        _isAdmin = currentUser.RoleId == 0;
        _product = product;
        
        Categories = new ObservableCollection<Category>();
        
        LoadCategories();
        CheckFavoriteStatus();
        
        if (_isAdmin)
        {
            IsReadOnly = false;
        }

        _productName = product.Name;
        _price = product.Price.ToString(CultureInfo.CurrentCulture);
        _stockQty = product.StockQty.ToString();
        _description = product.ShortDesc ?? string.Empty;
        _imagePath = product.ImagePath ?? string.Empty;
        _selectedCategory = product.Category;

        FavoriteCommand = new RelayCommand(_ => ToggleFavorite());
        SaveCommand = new RelayCommand(_ => Save());
        DeleteCommand = new RelayCommand(_ => Delete());
    }

    public Product Product
    {
        get => _product;
        set
        {
            _product = value;
            OnPropertyChanged();
        }
    }

    public bool IsReadOnly
    {
        get => _isReadOnly;
        set
        {
            _isReadOnly = value;
            OnPropertyChanged();
        }
    }

    public bool IsAdmin => _isAdmin;

    public Visibility SaveButtonVisibility => _isAdmin ? Visibility.Visible : Visibility.Collapsed;
    public Visibility DeleteButtonVisibility => _isAdmin ? Visibility.Visible : Visibility.Collapsed;

    public ObservableCollection<Category> Categories { get; }

    public string ProductName
    {
        get => _productName;
        set
        {
            _productName = value;
            OnPropertyChanged();
        }
    }

    public string Price
    {
        get => _price;
        set
        {
            _price = value;
            OnPropertyChanged();
        }
    }

    public string StockQty
    {
        get => _stockQty;
        set
        {
            _stockQty = value;
            OnPropertyChanged();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            _description = value;
            OnPropertyChanged();
        }
    }

    public string ImagePath
    {
        get => _imagePath;
        set
        {
            _imagePath = value;
            OnPropertyChanged();
        }
    }

    public Category? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            _selectedCategory = value;
            OnPropertyChanged();
        }
    }

    public string FavoriteButtonText => _isFavorite ? "Удалить из избранного" : "Добавить в избранное";

    public RelayCommand FavoriteCommand { get; }
    public RelayCommand SaveCommand { get; }
    public RelayCommand DeleteCommand { get; }

    public event Action<bool>? DialogResultChanged;

    private void LoadCategories()
    {
        using var db = new AppDbContext();
        var items = db.Categories
            .OrderBy(c => c.Name)
            .ToList();

        Categories.Clear();
        foreach (var category in items)
        {
            Categories.Add(category);
        }

        if (Categories.Any())
        {
            SelectedCategory = Categories.FirstOrDefault(c => c.CategoryId == _product.CategoryId) ?? Categories.First();
        }
    }

    private void CheckFavoriteStatus()
    {
        using var db = new AppDbContext();
        _isFavorite = db.Favorites
            .Any(f => f.UserId == _currentUser.UserId && f.ProductId == _product.ProductId);
        
        OnPropertyChanged(nameof(FavoriteButtonText));
    }

    private void ToggleFavorite()
    {
        try
        {
            using var db = new AppDbContext();
            
            if (_isFavorite)
            {
                var favorite = db.Favorites
                    .FirstOrDefault(f => f.UserId == _currentUser.UserId && f.ProductId == _product.ProductId);
                
                if (favorite != null)
                {
                    db.Favorites.Remove(favorite);
                    db.SaveChanges();
                    _isFavorite = false;
                    MessageBox.Show("Товар удален из избранного.", "Успех", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                var favorite = new Favorite
                {
                    UserId = _currentUser.UserId,
                    ProductId = _product.ProductId,
                    AddedAt = DateTime.UtcNow
                };
                
                db.Favorites.Add(favorite);
                db.SaveChanges();
                _isFavorite = true;
                MessageBox.Show("Товар добавлен в избранное.", "Успех", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            
            OnPropertyChanged(nameof(FavoriteButtonText));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при работе с избранным:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Save()
    {
        if (!_isAdmin)
        {
            return;
        }

        var name = _productName.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите название товара.", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_selectedCategory == null)
        {
            MessageBox.Show("Выберите категорию.", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(_price.Replace(',', '.'),
                     NumberStyles.Number,
                     CultureInfo.InvariantCulture,
                     out var price) || price <= 0)
        {
            MessageBox.Show("Введите корректную цену.", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(_stockQty, NumberStyles.Integer, CultureInfo.CurrentCulture, out var stock) ||
            stock < 0)
        {
            MessageBox.Show("Введите корректное количество.", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var product = db.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.ProductId == _product.ProductId);

            if (product == null)
            {
                MessageBox.Show("Товар не найден в базе данных.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            product.Name = name;
            product.CategoryId = _selectedCategory.CategoryId;
            product.Price = price;
            product.StockQty = stock;
            product.ShortDesc = string.IsNullOrWhiteSpace(_description)
                ? null
                : _description.Trim();
            product.ImagePath = string.IsNullOrWhiteSpace(_imagePath)
                ? null
                : _imagePath.Trim();
            product.UpdatedAt = DateTime.UtcNow;

            db.SaveChanges();

            _product.Name = product.Name;
            _product.CategoryId = product.CategoryId;
            _product.Category = product.Category;
            _product.Price = product.Price;
            _product.StockQty = product.StockQty;
            _product.ShortDesc = product.ShortDesc;
            _product.ImagePath = product.ImagePath;
            _product.UpdatedAt = product.UpdatedAt;
            
            OnPropertyChanged(nameof(Product));

            MessageBox.Show("Изменения сохранены.", "Успех", 
                MessageBoxButton.OK, MessageBoxImage.Information);
            
            DialogResultChanged?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении изменений:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Delete()
    {
        if (!_isAdmin)
        {
            return;
        }

        var result = MessageBox.Show(
            "Вы уверены, что хотите удалить этот товар?\nТовар будет помечен как неактивный.",
            "Подтверждение удаления",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result != MessageBoxResult.Yes)
        {
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var product = db.Products.FirstOrDefault(p => p.ProductId == _product.ProductId);

            if (product == null)
            {
                MessageBox.Show("Товар не найден в базе данных.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            product.IsActive = false;
            product.UpdatedAt = DateTime.UtcNow;

            db.SaveChanges();

            MessageBox.Show("Товар удален.", "Успех", 
                MessageBoxButton.OK, MessageBoxImage.Information);
            
            DialogResultChanged?.Invoke(true);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении товара:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}




