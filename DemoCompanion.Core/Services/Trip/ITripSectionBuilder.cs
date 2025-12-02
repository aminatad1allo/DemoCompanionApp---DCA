using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.App.Services.Trip
{
    /// <summary>
    /// Builds a TripSection model from detailed trip data.
    /// </summary>
    public interface ITripSectionBuilder
    {
        /// <summary>
        /// Converts a TripDetailsDto into a TripSection model for UI presentation.
        /// </summary>
        /// <param name="tripDetailsDto">The detailed trip data received from the backend.</param>
        /// <returns>A TripSection object suitable for display in the app.</returns>
        TripSection Build(TripDetailsDto tripDetailsDto);
    }
}
