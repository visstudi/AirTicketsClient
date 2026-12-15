using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System;

public partial class NavigationService : ObservableObject, INavigationService
{
	private readonly IServiceProvider _serviceProvider;
	[ObservableProperty]
	private ObservableObject? _currentViewModel;

    public NavigationService(IServiceProvider serviceProvider) => this._serviceProvider = serviceProvider;

    public void NavigateTo<TViewModel>() where TViewModel : ObservableObject
	{
		CurrentViewModel = _serviceProvider.GetRequiredService<TViewModel>();
	}
}
