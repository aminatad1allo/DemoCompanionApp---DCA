

namespace DemoCompanion.App.Services.Common
{
    /// <summary>
    /// Provides access to app-level preferences such as first-time open flags.
    /// </summary>
    public interface IAppPreferencesService
    {
        /// <summary>
        /// Indicates whether the app has been opened before.
        /// </summary>
        bool HasOpenedApp { get; }

        /// <summary>
        /// Marks the app as opened for the first time.
        /// </summary>
        void MarkAppAsOpened();
    }

}
