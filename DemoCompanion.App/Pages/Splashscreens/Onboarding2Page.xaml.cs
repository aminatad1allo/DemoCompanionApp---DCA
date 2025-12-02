using DemoCompanion.App.ViewModel.SplashScreen;
using DemoCompanion.App.Services.Common;
using DemoCompanionApp;
using static DemoCompanion.App.ViewModel.SplashScreen.SplashScreenViewModel;

namespace DemoCompanion.App.Pages.Splashscreens;

public partial class Onboarding2Page : ContentPage
{
    private readonly IAppPreferencesService _preferencesService;
    public Onboarding2Page()
	{
		InitializeComponent();
        _preferencesService = MauiProgram.ServiceProvider.GetRequiredService<IAppPreferencesService>();
    }

    protected override async void OnAppearing()

    {
        base.OnAppearing();


        _preferencesService.MarkAppAsOpened();
        await Task.Delay(2000);
        Console.WriteLine("MarkAppAsOpened uitgevoerd.");
        Console.WriteLine("Waarde opgeslagen? " + _preferencesService.HasOpenedApp);

        var loginShell = MauiProgram.ServiceProvider.GetRequiredService<LoginShell>();
        Application.Current.MainPage = loginShell;
        await Task.Delay(50);
        await loginShell.NavigateToLoginAsync();
    }
}