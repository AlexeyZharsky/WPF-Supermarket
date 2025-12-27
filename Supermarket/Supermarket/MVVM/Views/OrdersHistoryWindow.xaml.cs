using Supermarket.MVVM.Models;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class OrdersHistoryWindow
{
    public OrdersHistoryWindow(User currentUser)
    {
        InitializeComponent();
        
        var viewModel = new OrdersHistoryWindowViewModel(currentUser);
        DataContext = viewModel;
    }
}
