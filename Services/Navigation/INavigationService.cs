using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.ComponentModel;

public interface INavigationService : INotifyPropertyChanged
{
	ObservableObject? CurrentViewModel { get; }
	void NavigateTo<TViewModel>() where TViewModel : ObservableObject;
}
