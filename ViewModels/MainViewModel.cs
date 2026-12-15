using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

public partial class MainViewModel : ObservableObject
{
	public INavigationService Navigation { get; }

	public MainViewModel(INavigationService navigationService)
	{
		Navigation = navigationService;
	}

	// Navigation
	[RelayCommand]
	private void OpenFlights() => Navigation.NavigateTo<FlightsViewModel>();
}
