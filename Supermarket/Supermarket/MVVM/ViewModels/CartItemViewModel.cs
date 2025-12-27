using System;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using Supermarket.MVVM.Models;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.ViewModels;

public sealed class CartItemViewModel : INotifyPropertyChanged
{
    private int _quantity;
    private readonly int _productId;
    private readonly int _userId;

    public CartItemViewModel(int productId, string name, decimal price, int quantity = 1, int userId = 0)
    {
        _productId = productId;
        Name = name;
        Price = price;
        _quantity = quantity;
        _userId = userId;
    }

    public int ProductId => _productId;
    public string Name { get; }
    public decimal Price { get; }

    public int Quantity
    {
        get => _quantity;
        set
        {
            if (_quantity == value || value < 0)
            {
                return;
            }

            var oldQuantity = _quantity;
            _quantity = value;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(TotalPrice));

            if (_userId > 0)
            {
                SyncQuantityWithDatabase(oldQuantity, value);
            }
        }
    }

    public decimal TotalPrice => Price * Quantity;

    private void SyncQuantityWithDatabase(int oldQuantity, int newQuantity)
    {
        try
        {
            using var db = new AppDbContext();
            
            if (newQuantity > oldQuantity)
            {
                var product = db.Products.FirstOrDefault(p => p.ProductId == _productId);
                if (product != null && product.StockQty < newQuantity)
                {
                    _quantity = oldQuantity;
                    OnPropertyChanged(nameof(Quantity));
                    OnPropertyChanged(nameof(TotalPrice));
                    MessageBox.Show($"Недостаточно товара на складе. Доступно: {product.StockQty} шт.", "Внимание",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var toAdd = newQuantity - oldQuantity;
                for (int i = 0; i < toAdd; i++)
                {
                    db.CartItems.Add(new CartItem
                    {
                        UserId = _userId,
                        ProductId = _productId,
                        AddedAt = DateTime.UtcNow,
                        OrderId = null
                    });
                }
            }
            else if (newQuantity < oldQuantity)
            {
                var cartItems = db.CartItems
                    .Where(ci => ci.UserId == _userId && ci.ProductId == _productId && ci.OrderId == null)
                    .ToList();
                var toRemove = oldQuantity - newQuantity;
                for (int i = 0; i < toRemove && i < cartItems.Count; i++)
                {
                    db.CartItems.Remove(cartItems[i]);
                }
            }

            db.SaveChanges();
        }
        catch
        {
            _quantity = oldQuantity;
            OnPropertyChanged(nameof(Quantity));
            OnPropertyChanged(nameof(TotalPrice));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged(string propertyName)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}




