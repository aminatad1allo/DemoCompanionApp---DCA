using DemoCompanion.App.ViewModel.User;

namespace DemoCompanion.App.Pages;

public partial class UserPage : ContentPage
{
	public UserPage(UserViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}
