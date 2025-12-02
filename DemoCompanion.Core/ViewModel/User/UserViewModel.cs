
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DemoCompanion.App.Services.User;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.ViewModel.User
{
    /// <summary>
    /// ViewModel responsible for user password management.
    /// </summary>
    public sealed partial class UserViewModel : ObservableObject
    {
        private readonly IUserService _userService;
        private readonly IDialogService _dialogService;

        /// <summary>
        /// Initializes the UserViewModel with user and dialog services.
        /// </summary>
        public UserViewModel(IUserService userService, IDialogService dialogService)
        {
            _userService = userService;
            _dialogService = dialogService;
        }

        // Form properties bound to UI
        [ObservableProperty] private string currentPassword = string.Empty;
        [ObservableProperty] private string newPassword = string.Empty;
        [ObservableProperty] private bool isBusy;
        [ObservableProperty] private bool isCurrentPassword = true;
        [ObservableProperty] private bool isNewPassword = true;

        // Toggle icons change based on visibility state
        public string CurrentPasswordToggleIcon => IsCurrentPassword ? "hide_white.png" : "eye_white.png";
        public string NewPasswordToggleIcon => IsNewPassword ? "hide_white.png" : "eye_white.png";


        /// <summary>
        /// Toggles visibility of current password field.
        /// </summary>
        [RelayCommand]
        private void ToggleCurrentPasswordVisibility()
        {
            IsCurrentPassword = !IsCurrentPassword;
        }

        /// <summary>
        /// Toggles visibility of new password field.
        /// </summary>
        [RelayCommand]
        private void ToggleNewPasswordVisibility()
        {
            IsNewPassword = !IsNewPassword;
        }


        /// <summary>
        /// Attempts to change the user's password using the provided inputs.
        /// </summary>
        [RelayCommand]
        public async Task ChangePasswordAsync()
        {
            IsBusy = true;

            try
            {
                var changePasswordDto = new ChangePasswordDto
                {
                    CurrentPassword = CurrentPassword,
                    NewPassword = NewPassword
                };

                var response = await _userService.UpdatePasswordAsync(changePasswordDto);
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
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Fout", $"Er ging iets mis: {ex.Message}", "Ok");
            }
            finally
            {
                IsBusy = false;
            }
        }


        /// <summary>
        /// Updates toggle icon when current password visibility changes.
        /// </summary>
        partial void OnIsCurrentPasswordChanged(bool oldValue, bool newValue)
        {
            OnPropertyChanged(nameof(CurrentPasswordToggleIcon));
        }

        /// <summary>
        /// Updates toggle icon when new password visibility changes.
        /// </summary>
        partial void OnIsNewPasswordChanged(bool oldValue, bool newValue)
        {
            OnPropertyChanged(nameof(NewPasswordToggleIcon));
        }

        /// <summary>
        /// Resets the form fields and state to defaults.
        /// </summary>
        public void ResetForm()
        {
            CurrentPassword = string.Empty;
            NewPassword = string.Empty;

            IsCurrentPassword = true;
            IsNewPassword = true;

            IsBusy = false;
        }
    }
}
