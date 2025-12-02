
namespace DemoCompanion.App.Services.Auth
{

    /// <summary>
    /// Manages the user's session state, including user ID, role, and JWT token.
    /// </summary>
    public interface ISessionService
    {
        int? UserId { get; }
        string? UserRole { get; }
        string? JwtToken { get; }

        /// <summary>
        /// Stores a new JWT token and updates session state.
        /// </summary>
        /// <param name="token">The JWT token to save.</param>
        Task SetTokenAsync(string token);

        /// <summary>
        /// Clears all session data, effectively logging the user out.
        /// </summary>
        void ClearSession();

        /// <summary>
        /// Loads session data (like user ID, role, token) from persistent storage.
        /// </summary>
        Task LoadTokenDataAsync();
    }
}
