using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.ComponentModel;

public partial class FlightsViewModel(IFlightRepository repository) : ObservableObject
{
	public BindingList<FlightRowDto> Flights { get; } = [];

	[ObservableProperty]
	private bool _isLoading;

	[RelayCommand]
	private async Task LoadAllAsync()
	{
		_isLoading = true;
		try
		{
			var flights = await repository.GetAllAsync();

			Flights.Clear();
			foreach (var flight in flights)
			{
				Flights.Add(flight);
			}
		}
		finally { _isLoading = false; }
	}
}
