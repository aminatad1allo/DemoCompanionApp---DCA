

namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Provides a simple logging mechanism for application messages.
    /// </summary>
    public interface ILogService
    {
        /// <summary>
        /// Logs a message, typically to console or debug output.
        /// </summary>
        /// <param name="message">The message to log.</param>
        void Log(string message);
    }
}
