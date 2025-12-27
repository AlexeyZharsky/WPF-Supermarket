using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Supermarket.MVVM.Models;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.ViewModels;

public class MainWindowViewModel : BaseViewModel
{
    private readonly User _currentUser;
    private readonly bool _isAdmin;
    private readonly ObservableCollection<Product> _products = new();
    private readonly List<Product> _allProducts = new();
    private readonly ObservableCollection<CartItemViewModel> _cartItems = new();
    private readonly ObservableCollection<Category> _categories = new();
    private readonly ObservableCollection<Category> _filterCategories = new();
    private string _searchQuery = string.Empty;
    private SortOption _currentSort = SortOption.NameAsc;
    private int? _selectedCategoryId = null;
    private string _adminProductName = string.Empty;
    private string _adminPrice = string.Empty;
    private string _adminStock = string.Empty;
    private string _adminDescription = string.Empty;
    private string _adminImagePath = string.Empty;
    private Category? _selectedAdminCategory;

    public MainWindowViewModel(User currentUser)
    {
        _currentUser = currentUser;
        _isAdmin = currentUser.RoleId == 0;

        _cartItems.CollectionChanged += CartItems_CollectionChanged;
        
        if (_isAdmin)
        {
            LoadCategories();
        }
        LoadFilterCategories();
        LoadProducts();
        if (!_isAdmin)
        {
            LoadCartItems();
        }

        // Команды
        OrdersHistoryCommand = new RelayCommand(_ => OpenOrdersHistory());
        FavoritesCommand = new RelayCommand(_ => OpenFavorites());
        LogoutCommand = new RelayCommand(_ => Logout());
        AddToCartCommand = new RelayCommand(AddToCart);
        AddToFavoriteCommand = new RelayCommand(AddToFavorite);
        AddProductCommand = new RelayCommand(_ => AddProduct());
        RemoveFromCartCommand = new RelayCommand(RemoveFromCart);
        IncreaseQuantityCommand = new RelayCommand(IncreaseQuantity);
        DecreaseQuantityCommand = new RelayCommand(DecreaseQuantity);
        CheckoutCommand = new RelayCommand(_ => Checkout());
        OpenProductDetailCommand = new RelayCommand(OpenProductDetail);
    }

    public ObservableCollection<Product> Products => _products;
    public ObservableCollection<CartItemViewModel> CartItems => _cartItems;
    public ObservableCollection<Category> Categories => _categories;
    public ObservableCollection<Category> FilterCategories => _filterCategories;
    
    public decimal CartTotal => _cartItems.Sum(item => item.TotalPrice);
    public string CurrentUserLogin => _currentUser.Login;
    public Visibility AdminPanelVisibility => _isAdmin ? Visibility.Visible : Visibility.Collapsed;
    public Visibility UserPanelVisibility => _isAdmin ? Visibility.Collapsed : Visibility.Visible;

    public string SearchQuery
    {
        get => _searchQuery;
        set
        {
            _searchQuery = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    public string AdminProductName
    {
        get => _adminProductName;
        set
        {
            _adminProductName = value;
            OnPropertyChanged();
        }
    }

    public string AdminPrice
    {
        get => _adminPrice;
        set
        {
            _adminPrice = value;
            OnPropertyChanged();
        }
    }

    public string AdminStock
    {
        get => _adminStock;
        set
        {
            _adminStock = value;
            OnPropertyChanged();
        }
    }

    public string AdminDescription
    {
        get => _adminDescription;
        set
        {
            _adminDescription = value;
            OnPropertyChanged();
        }
    }

    public string AdminImagePath
    {
        get => _adminImagePath;
        set
        {
            _adminImagePath = value;
            OnPropertyChanged();
        }
    }

    public Category? SelectedAdminCategory
    {
        get => _selectedAdminCategory;
        set
        {
            _selectedAdminCategory = value;
            OnPropertyChanged();
        }
    }

    public int? SelectedCategoryId
    {
        get => _selectedCategoryId;
        set
        {
            _selectedCategoryId = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    public SortOption CurrentSort
    {
        get => _currentSort;
        set
        {
            _currentSort = value;
            OnPropertyChanged();
            ApplyFilters();
        }
    }

    public RelayCommand OrdersHistoryCommand { get; }
    public RelayCommand FavoritesCommand { get; }
    public RelayCommand LogoutCommand { get; }
    public RelayCommand AddToCartCommand { get; }
    public RelayCommand AddToFavoriteCommand { get; }
    public RelayCommand AddProductCommand { get; }
    public RelayCommand RemoveFromCartCommand { get; }
    public RelayCommand IncreaseQuantityCommand { get; }
    public RelayCommand DecreaseQuantityCommand { get; }
    public RelayCommand CheckoutCommand { get; }
    public RelayCommand OpenProductDetailCommand { get; }

    public event Action<User>? LogoutRequested;
    public event Action<User>? OrdersHistoryRequested;
    public event Action<User>? FavoritesRequested;
    public event Action<Product, User>? ProductDetailRequested;

    public void OnWindowActivated()
    {
        if (!_isAdmin)
        {
            LoadCartItems();
        }
    }

    private void LoadProducts()
    {
        using var db = new AppDbContext();
        var items = db.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .ToList();

        _allProducts.Clear();
        _allProducts.AddRange(items);

        ApplyFilters();
    }

    private void LoadCategories()
    {
        using var db = new AppDbContext();
        var items = db.Categories
            .OrderBy(c => c.Name)
            .ToList();

        _categories.Clear();
        foreach (var category in items)
        {
            _categories.Add(category);
        }

        if (!_categories.Any())
        {
            MessageBox.Show("Сначала создайте хотя бы одну категорию в базе данных.", "Внимание",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            SelectedAdminCategory = _categories.First();
        }
    }

    private void LoadFilterCategories()
    {
        using var db = new AppDbContext();
        var items = db.Categories
            .OrderBy(c => c.Name)
            .ToList();

        _filterCategories.Clear();
        foreach (var category in items)
        {
            _filterCategories.Add(category);
        }
    }

    private void ApplyFilters()
    {
        IEnumerable<Product> query = _allProducts;

        if (!string.IsNullOrWhiteSpace(_searchQuery))
        {
            query = query.Where(p => p.Name.Contains(_searchQuery, StringComparison.OrdinalIgnoreCase));
        }

        if (_selectedCategoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == _selectedCategoryId.Value);
        }

        query = _currentSort switch
        {
            SortOption.PriceAsc => query.OrderBy(p => p.Price),
            SortOption.PriceDesc => query.OrderByDescending(p => p.Price),
            _ => query.OrderBy(p => p.Name)
        };

        _products.Clear();
        foreach (var product in query)
        {
            _products.Add(product);
        }
    }

    private void OpenOrdersHistory()
    {
        OrdersHistoryRequested?.Invoke(_currentUser);
    }

    private void OpenFavorites()
    {
        FavoritesRequested?.Invoke(_currentUser);
    }

    private void Logout()
    {
        LogoutRequested?.Invoke(_currentUser);
    }

    private void LoadCartItems()
    {
        try
        {
            using var db = new AppDbContext();
            var cartItems = db.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == _currentUser.UserId && ci.OrderId == null)
                .ToList();

            var grouped = cartItems
                .GroupBy(ci => ci.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Product = g.First().Product,
                    Quantity = g.Count()
                })
                .ToList();

            _cartItems.Clear();
            foreach (var item in grouped)
            {
                var viewModel = new CartItemViewModel(
                    item.ProductId,
                    item.Product.Name,
                    item.Product.Price,
                    item.Quantity,
                    _currentUser.UserId);
                _cartItems.Add(viewModel);
            }

            OnPropertyChanged(nameof(CartTotal));
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке корзины:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddToCart(object? parameter)
    {
        if (parameter is not Product product)
        {
            return;
        }

        try
        {
            using var db = new AppDbContext();
            
            var dbProduct = db.Products.FirstOrDefault(p => p.ProductId == product.ProductId);
            if (dbProduct == null)
            {
                MessageBox.Show("Товар не найден.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var cartItemCount = db.CartItems
                .Count(ci => ci.UserId == _currentUser.UserId 
                    && ci.ProductId == product.ProductId 
                    && ci.OrderId == null);

            if (cartItemCount >= dbProduct.StockQty)
            {
                MessageBox.Show($"Недостаточно товара на складе. Доступно: {dbProduct.StockQty} шт.", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var newCartItem = new CartItem
            {
                UserId = _currentUser.UserId,
                ProductId = product.ProductId,
                AddedAt = DateTime.UtcNow,
                OrderId = null
            };
            db.CartItems.Add(new CartItem
            {
                UserId = _currentUser.UserId,
                ProductId = product.ProductId,
                AddedAt = DateTime.UtcNow
            });

            db.SaveChanges();
            
            LoadCartItems();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении в корзину:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void AddToFavorite(object? parameter)
    {
        if (parameter is not Product product)
        {
            return;
        }

        using var db = new AppDbContext();
        var existingFavorite = db.Favorites
            .FirstOrDefault(f => f.UserId == _currentUser.UserId && f.ProductId == product.ProductId);

        if (existingFavorite != null)
        {
            db.Favorites.Remove(existingFavorite);
            db.SaveChanges();
            MessageBox.Show("Товар удален из избранного.", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        else
        {
            var favorite = new Favorite
            {
                UserId = _currentUser.UserId,
                ProductId = product.ProductId,
                AddedAt = DateTime.UtcNow
            };
            db.Favorites.Add(favorite);
            db.SaveChanges();
            MessageBox.Show("Товар добавлен в избранное.", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void AddProduct()
    {
        if (!_isAdmin)
        {
            MessageBox.Show("Недостаточно прав для добавления товара.", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var name = _adminProductName.Trim();
        var description = string.IsNullOrWhiteSpace(_adminDescription)
            ? null
            : _adminDescription.Trim();
        var imagePath = string.IsNullOrWhiteSpace(_adminImagePath)
            ? null
            : _adminImagePath.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите название товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_selectedAdminCategory == null)
        {
            MessageBox.Show("Выберите категорию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(_adminPrice, NumberStyles.Number, CultureInfo.CurrentCulture, out var price) ||
            price <= 0)
        {
            MessageBox.Show("Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(_adminStock, NumberStyles.Integer, CultureInfo.CurrentCulture, out var stock) ||
            stock < 0)
        {
            MessageBox.Show("Введите корректное количество.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var product = new Product
            {
                Name = name,
                CategoryId = _selectedAdminCategory.CategoryId,
                Price = price,
                StockQty = stock,
                ShortDesc = description,
                ImagePath = imagePath,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            db.Products.Add(product);
            db.SaveChanges();

            MessageBox.Show("Товар успешно добавлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            AdminProductName = string.Empty;
            AdminPrice = string.Empty;
            AdminStock = string.Empty;
            AdminDescription = string.Empty;
            AdminImagePath = string.Empty;
            SelectedAdminCategory = _categories.Any() ? _categories.First() : null;

            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении товара:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RemoveFromCart(object? parameter)
    {
        if (parameter is not CartItemViewModel item)
        {
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var cartItems = db.CartItems
                .Where(ci => ci.UserId == _currentUser.UserId
                    && ci.ProductId == item.ProductId
                    && ci.OrderId == null)
                .ToList();

            foreach (var cartItem in cartItems)
            {
                db.CartItems.Remove(cartItem);
            }

            db.SaveChanges();

            LoadCartItems();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении из корзины:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void IncreaseQuantity(object? parameter)
    {
        if (parameter is not CartItemViewModel item)
            return;

        try
        {
            using var db = new AppDbContext();

            var product = db.Products.First(p => p.ProductId == item.ProductId);

            var currentQty = db.CartItems.Count(ci =>
                ci.UserId == _currentUser.UserId &&
                ci.ProductId == item.ProductId &&
                ci.OrderId == null);

            if (currentQty >= product.StockQty)
            {
                MessageBox.Show("Недостаточно товара на складе");
                return;
            }

            db.CartItems.Add(new CartItem
            {
                UserId = _currentUser.UserId,
                ProductId = item.ProductId,
                AddedAt = DateTime.UtcNow
            });

            db.SaveChanges();
            LoadCartItems();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }


    private void DecreaseQuantity(object? parameter)
    {
        if (parameter is not CartItemViewModel item)
            return;

        try
        {
            using var db = new AppDbContext();

            var cartItem = db.CartItems
                .FirstOrDefault(ci =>
                    ci.UserId == _currentUser.UserId &&
                    ci.ProductId == item.ProductId &&
                    ci.OrderId == null);

            if (cartItem == null)
                return;

            db.CartItems.Remove(cartItem);
            db.SaveChanges();

            LoadCartItems();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }


    private void Checkout()
    {
        if (!_cartItems.Any())
        {
            MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var addressDialog = new Views.AddressInputDialog();
        if (addressDialog.ShowDialog() != true || string.IsNullOrWhiteSpace(addressDialog.Address))
        {
            return;
        }

        var address = addressDialog.Address.Trim();

        try
        {
            using var db = new AppDbContext();
            
            var initialStatus = db.OrderStatuses
                .OrderBy(os => os.OrderStatusId)
                .FirstOrDefault();

            if (initialStatus == null)
            {
                MessageBox.Show("Не найден начальный статус заказа. Обратитесь к администратору.", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var cartItems = db.CartItems
                .Include(ci => ci.Product)
                .Where(ci => ci.UserId == _currentUser.UserId && ci.OrderId == null)
                .ToList();

            if (!cartItems.Any())
            {
                MessageBox.Show("Корзина пуста.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var groupedCartItems = cartItems
                .GroupBy(ci => ci.ProductId)
                .Select(g => new
                {
                    ProductId = g.Key,
                    Product = g.First().Product,
                    Quantity = g.Count()
                })
                .ToList();

            var insufficientProducts = new List<string>();
            foreach (var item in groupedCartItems)
            {
                if (item.Product.StockQty < item.Quantity)
                {
                    insufficientProducts.Add($"{item.Product.Name} (требуется: {item.Quantity}, доступно: {item.Product.StockQty})");
                }
            }

            if (insufficientProducts.Any())
            {
                var message = "Недостаточно товаров на складе:\n" + string.Join("\n", insufficientProducts);
                MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                LoadCartItems();
                return;
            }

            foreach (var item in groupedCartItems)
            {
                item.Product.StockQty -= item.Quantity;
                item.Product.UpdatedAt = DateTime.UtcNow;
            }

            var totalAmount = cartItems.Sum(ci => ci.Product.Price);

            var order = new Order
            {
                UserId = _currentUser.UserId,
                AddressLine = address,
                CurrentStatusId = initialStatus.OrderStatusId,
                TotalAmount = totalAmount,
                CreatedAt = DateTime.UtcNow
            };

            db.Orders.Add(order);
            db.SaveChanges(); 

            foreach (var cartItem in cartItems)
            {
                cartItem.OrderId = order.OrderId;
            }

            var statusHistory = new OrderStatusHistory
            {
                OrderId = order.OrderId,
                UserId = _currentUser.UserId,
                ChangedAt = DateTime.UtcNow
            };
            db.OrderStatusHistories.Add(statusHistory);

            db.SaveChanges();

            MessageBox.Show($"Заказ №{order.OrderId} на сумму {totalAmount:0.00} руб. успешно оформлен!", "Успех", 
                MessageBoxButton.OK, MessageBoxImage.Information);
            
            LoadCartItems();
            LoadProducts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при оформлении заказа:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void OpenProductDetail(object? parameter)
    {
        if (parameter is not Product product)
        {
            return;
        }

        using var db = new AppDbContext();
        var fullProduct = db.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.ProductId == product.ProductId);

        if (fullProduct == null)
        {
            MessageBox.Show("Товар не найден.", "Ошибка", 
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        ProductDetailRequested?.Invoke(fullProduct, _currentUser);
    }

    private void CartItems_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (CartItemViewModel item in e.NewItems)
            {
                item.PropertyChanged += CartItem_PropertyChanged;
            }
        }

        if (e.OldItems != null)
        {
            foreach (CartItemViewModel item in e.OldItems)
            {
                item.PropertyChanged -= CartItem_PropertyChanged;
            }
        }

        OnPropertyChanged(nameof(CartTotal));
    }

    private void CartItem_PropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CartItemViewModel.TotalPrice) || 
            e.PropertyName == nameof(CartItemViewModel.Quantity))
        {
            OnPropertyChanged(nameof(CartTotal));
        }
    }

    public void RefreshProducts()
    {
        LoadProducts();
    }

    public enum SortOption
    {
        NameAsc,
        PriceAsc,
        PriceDesc
    }
}

