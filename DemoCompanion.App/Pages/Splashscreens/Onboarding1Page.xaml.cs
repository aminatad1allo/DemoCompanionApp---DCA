using DemoCompanion.App.Services.Common;
using DemoCompanionApp;

namespace DemoCompanion.App.Pages.Splashscreens;

public partial class Onboarding1Page : ContentPage
{
    private readonly IAppPreferencesService _preferencesService;
    public Onboarding1Page()
	{
		InitializeComponent();
        _preferencesService = MauiProgram.ServiceProvider.GetRequiredService<IAppPreferencesService>();
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.Delay(4000);
        _preferencesService.MarkAppAsOpened();
        await Shell.Current.GoToAsync("//Onboarding2Page");
    }
}