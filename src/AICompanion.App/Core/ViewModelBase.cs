using CommunityToolkit.Mvvm.ComponentModel;

namespace AICompanion.App.Core;

/// <summary>
/// Base class for all ViewModels. Inherits from ObservableObject which provides
/// INotifyPropertyChanged implementation via CommunityToolkit.Mvvm.
/// </summary>
public abstract class ViewModelBase : ObservableObject
{
    private bool _isBusy;

    /// <summary>
    /// Indicates if the ViewModel is currently processing an operation.
    /// </summary>
    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }
}
