using DemoCompanion.App.ViewModel.Trip;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.Trip
{
    /// <summary>
    /// Builds Trip DTOs from the TripsViewModel data.
    /// </summary>
    public interface ITripBuilderService
    {
        /// <summary>
        /// Constructs a TripDto object based on the current state of the TripsViewModel.
        /// </summary>
        /// <param name="tripsViewModel">The view model containing trip form data.</param>
        /// <returns>A TripDto ready to be sent to the backend.</returns>
        TripDto BuildTrip(TripsViewModel tripsViewModel);
    }
}
