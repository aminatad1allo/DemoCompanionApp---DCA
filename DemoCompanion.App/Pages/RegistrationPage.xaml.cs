using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.ViewModel.Auth;
using DemoCompanionApp;

namespace DemoCompanion.App.Pages;

public partial class RegistrationPage : ContentPage
{
    private readonly ISessionService _sessionService;
    public RegistrationPage(AuthViewModel vm, ISessionService sessionService)
	{
		InitializeComponent();
        BindingContext = vm;
        _sessionService = sessionService;
    }
  

}
