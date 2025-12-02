
namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Provides methods to display dialogs or alerts to the user.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Shows an alert dialog with a title, message, and cancel button text.
        /// </summary>
        /// <param name="title">The title of the alert dialog.</param>
        /// <param name="message">The message content of the alert.</param>
        /// <param name="cancel">The text for the cancel button.</param>
        Task ShowAlertAsync(string title, string message, string cancel);
    }
}
