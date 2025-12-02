using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.App.ViewModel.Auth
{
    /// <summary>
    /// ViewModel for authentication (login, registration, logout).
    /// </summary>
    public sealed partial class AuthViewModel : ObservableObject
    {

        private readonly IAuthService _authService;
        private readonly ISessionService _sessionService;
        private readonly IDialogService _dialogService;
        private readonly IMainThreadService _mainThreadService;
        private readonly INavigationService _navigationService;

        /// <summary>Email address entered by the user.</summary>
        [ObservableProperty] private string email = string.Empty;

        /// <summary>Password entered by the user.</summary>
        [ObservableProperty] private string password = string.Empty;

        /// <summary>Role selected by the user during registration.</summary>
        [ObservableProperty] private Role userRole;

        // <summary>Indicates if an operation is in progress.</summary>
        [ObservableProperty] private bool isBusy;

        /// <summary>Controls password visibility (hidden by default).</summary>
        [ObservableProperty] private bool isPassword = true;

        /// <summary>Returns icon based on password visibility.</summary>
        public string PasswordToggleIcon => IsPassword ? "hide_white.png" :"eye_white.png";

        /// <summary>User name entered during registration.</summary>
        [ObservableProperty] private string name = string.Empty;

        /// <summary>List of available roles.</summary>
        public List<Role> AvailableRoles { get; } = Enum.GetValues(typeof(Role)).Cast<Role>().ToList();


        /// <summary>
        /// Initializes a new instance of <see cref="AuthViewModel"/>.
        /// </summary>
        public AuthViewModel(IAuthService authService, 
            ISessionService sessionService, 
            IDialogService dialogService, 
            IMainThreadService mainThreadService,
            INavigationService navigationService)
        {
            _authService = authService;
            _sessionService = sessionService;
            _dialogService = dialogService;
            _navigationService = navigationService;
            _mainThreadService = mainThreadService;
        }


        /// <summary>
        /// Attempts to login with the provided email and password.
        /// </summary>
        [RelayCommand]
        public async Task LoginAsync()
        {
            IsBusy = true;

            try
            {
                var loginDto = new LoginDto
                {
                    Email = Email,
                    Password = Password
                };

                var response = await _authService.LoginAsync(loginDto);

                if (response.Success && response.Data != null)
                {
                    await _sessionService.SetTokenAsync(response.Data.UserToken);
                    ResetForm();

                    await _mainThreadService.RunOnMainThreadAsync(async () =>
                    {
                        await _navigationService.ShowLoadingPageAsync();
                    });

                    await Task.Delay(100);


                    var role = _sessionService.UserRole?.ToLower();
                    if (role == "sales")
                    {
                        await _mainThreadService.RunOnMainThreadAsync(async () =>
                        {
                            await _navigationService.NavigateToTripOverviewPageAsync();
                        });
                    }
                    else if (role == "admin")
                    {
                        await _mainThreadService.RunOnMainThreadAsync(async () =>
                        {
                            await _navigationService.NavigateToRegisterPageAsync();
                        });
                    }

                    else
                    {
                        await _dialogService.ShowAlertAsync("Fout", "Onbekende rol", "OK");
                    }
                }
                else
                {
                    await _dialogService.ShowAlertAsync("Fout","Ongeldige inloggegevens.", "Ok");
                }
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>
        /// Registers a new user with the entered details.
        /// </summary>
        [RelayCommand]
        public async Task RegistrationAsync()
        {


            var registrationDto = new RegistrationDto
            {
                Email = Email,
                UserRole = UserRole,
                Name = Name
            };

            var response = await _authService.RegisterAsync(registrationDto);

            if (response.Success && response.Data != null)
            {
                ResetForm();
                await _dialogService.ShowAlertAsync("Geslaagd", $"{response.Message}", "Ok");
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message, "Ok");
            }
        }


        /// <summary>
        /// Logs out the current user and clears session.
        /// </summary>
        [RelayCommand]
        public async Task LogoutAsync()
        {
            _sessionService.ClearSession();
            ResetForm();

            await _mainThreadService.RunOnMainThreadAsync(async () =>
            {
                await _navigationService.NavigateToLoginPageAsync();
            });
        }

        /// <summary>
        /// Toggles password visibility.
        /// </summary>
        [RelayCommand]
        private void TogglePasswordVisibility()
        {
            IsPassword = !IsPassword;
        }

        /// <summary>
        /// Updates the icon when password visibility changes.
        /// </summary>
        partial void OnIsPasswordChanged(bool oldValue, bool newValue)
        {
            OnPropertyChanged(nameof(PasswordToggleIcon));
        }

        /// <summary>
        /// Clears all form fields.
        /// </summary>
        public void ResetForm()
        {
            Email = string.Empty;
            Password = string.Empty;
            Name = string.Empty;
            UserRole = default;
            IsBusy = false;
        }


    }
}