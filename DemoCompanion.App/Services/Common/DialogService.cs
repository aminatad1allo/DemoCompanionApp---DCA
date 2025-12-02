using DemoCompanion.App.Services.Common;

namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Provides a simple implementation to show alert dialogs in the app UI.
    /// </summary>
    public class DialogService : IDialogService
    {
        /// <summary>
        /// Displays an alert dialog with the specified title, message, and cancel button text.
        /// </summary>
        public Task ShowAlertAsync(string title, string message, string cancel)
        {
            return Shell.Current.DisplayAlert(title, message, cancel);
        }
    }
}
