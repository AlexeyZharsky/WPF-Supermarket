using System.Windows;
using Supermarket.MVVM.Models;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class ProductDetailWindow : Window
{
    private readonly ProductDetailWindowViewModel _viewModel;

    public ProductDetailWindow(Product product, User currentUser)
    {
        InitializeComponent();
        
        _viewModel = new ProductDetailWindowViewModel(product, currentUser);
        DataContext = _viewModel;

        _viewModel.DialogResultChanged += OnDialogResultChanged;
    }

    private void OnDialogResultChanged(bool result)
    {
        DialogResult = result;
        if (result)
        {
            Close();
        }
    }
}
