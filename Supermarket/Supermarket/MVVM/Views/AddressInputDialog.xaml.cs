using System.Windows;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.Views;

public partial class AddressInputDialog : Window
{
    private readonly AddressInputDialogViewModel _viewModel;

    public string Address { get; private set; } = string.Empty;

    public AddressInputDialog()
    {
        InitializeComponent();
        
        _viewModel = new AddressInputDialogViewModel();
        DataContext = _viewModel;

        _viewModel.OkClicked += OnOkClicked;
        AddressTextBox.Focus();
    }

    private void OnOkClicked(string address)
    {
        Address = address;
        DialogResult = true;
        Close();
    }
}
