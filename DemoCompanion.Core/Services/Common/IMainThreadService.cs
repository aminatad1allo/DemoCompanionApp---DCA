namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Provides methods to execute actions on the main UI thread.
    /// </summary>
    public interface IMainThreadService
    {
        /// <summary>
        /// Runs an asynchronous action on the main thread.
        /// </summary>
        /// <param name="action">The asynchronous function to execute.</param>
        Task RunOnMainThreadAsync(Func<Task> action);

        /// <summary>
        /// Runs a synchronous action on the main thread.
        /// </summary>
        /// <param name="action">The action to execute.</param>
        void RunOnMainThread(Action action);
    }

}
