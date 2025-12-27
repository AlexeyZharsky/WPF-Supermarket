using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using Supermarket.MVVM.Models;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.ViewModels;

public class FavoritesWindowViewModel : BaseViewModel
{
    private readonly User _currentUser;

    public FavoritesWindowViewModel(User currentUser)
    {
        _currentUser = currentUser;
        FavoriteProducts = new ObservableCollection<Product>();
        LoadFavorites();

        OpenProductDetailCommand = new RelayCommand(OpenProductDetail);
        AddToCartCommand = new RelayCommand(AddToCart);
        RemoveFromFavoritesCommand = new RelayCommand(RemoveFromFavorites);
    }

    public ObservableCollection<Product> FavoriteProducts { get; }

    public RelayCommand OpenProductDetailCommand { get; }
    public RelayCommand AddToCartCommand { get; }
    public RelayCommand RemoveFromFavoritesCommand { get; }

    public event Action<Product, User>? ProductDetailRequested;

    private void LoadFavorites()
    {
        using var db = new AppDbContext();
        var favorites = db.Favorites
            .Include(f => f.Product)
            .ThenInclude(p => p.Category)
            .Where(f => f.UserId == _currentUser.UserId && f.Product.IsActive)
            .Select(f => f.Product)
            .ToList();

        FavoriteProducts.Clear();
        foreach (var product in favorites)
        {
            FavoriteProducts.Add(product);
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
        LoadFavorites();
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
            
            var newCartItem = new CartItem
            {
                UserId = _currentUser.UserId,
                ProductId = product.ProductId,
                AddedAt = DateTime.UtcNow,
                OrderId = null
            };
            db.CartItems.Add(newCartItem);
            db.SaveChanges();
            
            MessageBox.Show("Товар добавлен в корзину.", "Успех",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при добавлении в корзину:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void RemoveFromFavorites(object? parameter)
    {
        if (parameter is not Product product)
        {
            return;
        }

        try
        {
            using var db = new AppDbContext();
            var favorite = db.Favorites
                .FirstOrDefault(f => f.UserId == _currentUser.UserId && f.ProductId == product.ProductId);

            if (favorite != null)
            {
                db.Favorites.Remove(favorite);
                db.SaveChanges();
                MessageBox.Show("Товар удален из избранного.", "Успех",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                LoadFavorites();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при удалении из избранного:\n{ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}




