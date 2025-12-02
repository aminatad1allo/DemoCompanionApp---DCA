using DemoCompanion.App.ViewModel.SplashScreen;

namespace DemoCompanion.App.Pages.Splashscreens;

public partial class SplashScreenPage : ContentPage
{
	public SplashScreenPage(SplashScreenViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is SplashScreenViewModel vm)
            await vm.InitializeAsync();
    }


}