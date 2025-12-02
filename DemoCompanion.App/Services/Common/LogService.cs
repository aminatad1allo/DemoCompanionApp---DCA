using DemoCompanion.App.Services.Common;


namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Simple implementation of a logging service that writes messages to the debug output.
    /// </summary>
    public class LogService : ILogService
    {
        /// <summary>
        /// Logs a message to the system debug output.
        /// </summary>
        /// <param name="message">The message to log.</param>
        public void Log(string message)
        {
            System.Diagnostics.Debug.WriteLine(message);
        }
    }

}
