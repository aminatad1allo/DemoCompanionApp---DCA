
namespace DemoCompanion.App.Services.Common
{

    /// <summary>
    /// Manages simple app preferences like tracking if the app was opened before.
    /// </summary
    public class AppPreferencesService : IAppPreferencesService
    {
       
        private const string HasOpenedAppKey = "HasOpenedApp";

        /// <summary>
        /// Indicates whether the app has been opened before (used for onboarding).
        /// </summary>
        public bool HasOpenedApp => Preferences.Get(HasOpenedAppKey, false);


        /// <summary>
        /// Marks the app as opened, so onboarding screens can be skipped next time.
        /// </summary>
        public void MarkAppAsOpened() => Preferences.Set(HasOpenedAppKey, true);
    }

}
