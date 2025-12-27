using System.Collections.ObjectModel;
using System.Linq;
using Supermarket.MVVM.Models;
using Microsoft.EntityFrameworkCore;

namespace Supermarket.MVVM.ViewModels;

public class OrdersHistoryWindowViewModel : BaseViewModel
{
    private readonly User _currentUser;

    public OrdersHistoryWindowViewModel(User currentUser)
    {
        _currentUser = currentUser;
        Orders = new ObservableCollection<Order>();
        LoadOrders();
    }

    public ObservableCollection<Order> Orders { get; }

    private void LoadOrders()
    {
        using var db = new AppDbContext();
        var orders = db.Orders
            .Include(o => o.CurrentStatus)
            .Where(o => o.UserId == _currentUser.UserId)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();

        Orders.Clear();
        foreach (var order in orders)
        {
            Orders.Add(order);
        }
    }
}




