using System.Windows;
using Supermarket.MVVM.Models;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class FavoritesWindow : Window
{
    private readonly FavoritesWindowViewModel _viewModel;

    public FavoritesWindow(User currentUser)
    {
        InitializeComponent();
        
        _viewModel = new FavoritesWindowViewModel(currentUser);
        DataContext = _viewModel;

        _viewModel.ProductDetailRequested += OnProductDetailRequested;
    }

    private void OnProductDetailRequested(Product product, User user)
    {
        var detailWindow = new ProductDetailWindow(product, user);
        detailWindow.ShowDialog();
    }
}
