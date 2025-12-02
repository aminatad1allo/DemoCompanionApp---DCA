using DemoCompanion.Models.DTOs;

namespace DemoCompanionApp.Services.Trip
{
    /// <summary>
    /// Defines trip operations such as create, update, fetch, issue, and recall.
    /// </summary>
    public interface ITripService
    {
        /// <summary>
        /// Saves a new trip to the backend.
        /// </summary>
        /// <param name="createTripDto">The trip data to create.</param>
        /// <returns>A response containing the saved trip details.</returns>
        Task<ResponseDto<TripDetailsDto>> SaveTripAsync(TripDto createTripDto);

        /// <summary>
        /// Retrieves details of a specific trip by its ID.
        /// </summary>
        /// <param name="tripId">The ID of the trip to retrieve.</param>
        /// <returns>A response with trip details if found.</returns>
        Task<ResponseDto<TripDetailsDto>> GetTripAsync(int tripId);

        /// <summary>
        /// Updates an existing trip with new data.
        /// </summary>
        /// <param name="tripId">The ID of the trip to update.</param>
        /// <param name="tripDto">The updated trip data.</param>
        /// <returns>A response with updated trip details.</returns>
        Task<ResponseDto<TripDetailsDto>> UpdateTripAsync(int tripId, TripDto tripDto);


        /// <summary>
        /// Simulates issuing a trip to a vehicle (e.g., dispatch).
        /// </summary>
        /// <param name="tripId">The ID of the trip to issue.</param>
        /// <returns>A response with updated trip status.</returns>
        Task<ResponseDto<TripDetailsDto>> SimulateSendingTrip(int tripId);

        /// <summary>
        /// Recalls a trip, pulling it back from the vehicle.
        /// </summary>
        /// <param name="tripId">The ID of the trip to recall.</param>
        /// <returns>A response with updated trip data.</returns>
        Task<ResponseDto<TripDetailsDto>> RecallTripAsync(int tripId);

        /// <summary>
        /// Retrieves all trips associated with a specific user.
        /// </summary>
        /// <param name="userId">The user ID whose trips to fetch.</param>
        /// <returns>A response containing a list of trip details.</returns>
        Task<ResponseDto<List<TripDetailsDto>>> GetAllTrips(int userId);

    }
}
