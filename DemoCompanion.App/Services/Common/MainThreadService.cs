
namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Provides methods to execute actions on the main UI thread.
    /// </summary>
    public class MainThreadService : IMainThreadService
    {
        /// <summary>
        /// Executes an asynchronous action on the main thread.
        /// Useful for UI updates that require awaiting.
        /// </summary>
        public Task RunOnMainThreadAsync(Func<Task> action)
        {
            return MainThread.InvokeOnMainThreadAsync(action);
        }

        /// <summary>
        /// Executes a synchronous action on the main thread.
        /// Useful for immediate UI operations.
        /// </summary>
        public void RunOnMainThread(Action action)
        {
            MainThread.BeginInvokeOnMainThread(action);
        }
    }
}
