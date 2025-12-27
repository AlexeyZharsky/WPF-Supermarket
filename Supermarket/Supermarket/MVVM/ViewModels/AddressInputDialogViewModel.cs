using System;
using Supermarket.MVVM.ViewModels;

namespace Supermarket.MVVM.ViewModels;

public class AddressInputDialogViewModel : BaseViewModel
{
    private string _address = string.Empty;

    public AddressInputDialogViewModel()
    {
        OkCommand = new RelayCommand(_ => Ok(), _ => !string.IsNullOrWhiteSpace(_address));
    }

    public string Address
    {
        get => _address;
        set
        {
            _address = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(CanOk));
        }
    }

    public bool CanOk => !string.IsNullOrWhiteSpace(_address);

    public RelayCommand OkCommand { get; }

    public event Action<string>? OkClicked;

    private void Ok()
    {
        OkClicked?.Invoke(_address.Trim());
    }
}




