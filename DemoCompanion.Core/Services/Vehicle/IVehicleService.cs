
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.Vehicle
{
    /// <summary>
    /// Defines operations for managing vehicles such as create, update, retrieve, and list.
    /// </summary>
    public interface IVehicleService
    {
        /// <summary>
        /// Saves a new vehicle linked to a user.
        /// </summary>
        /// <param name="userId">The ID of the user owning the vehicle.</param>
        /// <param name="vehicleDto">The vehicle data to save.</param>
        /// <returns>A response with the saved vehicle details.</returns>
        Task<ResponseDto<VehicleDetailsDto>> SaveVehicleAsync(int userId, VehicleDto vehicleDto);

        /// <summary>
        /// Retrieves details for a specific vehicle by its ID.
        /// </summary>
        /// <param name="vehicleId">The ID of the vehicle to fetch.</param>
        /// <returns>A response with vehicle details if found.</returns>
        Task<ResponseDto<VehicleDetailsDto>> GetVehicleAsync(int vehicleId);

        /// <summary>
        /// Updates an existing vehicle with new data.
        /// </summary>
        /// <param name="vehicleId">The ID of the vehicle to update.</param>
        /// <param name="vehicleDto">The updated vehicle data.</param>
        /// <returns>A response with updated vehicle details.</returns>
        Task<ResponseDto<VehicleDetailsDto>> UpdateVehicleAsync(int vehicleId, VehicleDto vehicleDto);

        /// <summary>
        /// Gets all online vehicles associated with a user.
        /// </summary>
        /// <param name="userId">The user ID to filter vehicles.</param>
        /// <returns>A response containing a list of online vehicles.</returns>
        Task<ResponseDto<List<VehicleDetailsDto>>> GetOnlineVehicleAsync(int userId);

        /// <summary>
        /// Retrieves all vehicles linked to a user.
        /// </summary>
        /// <param name="userId">The user ID to fetch vehicles for.</param>
        /// <returns>A response with a list of all vehicles.</returns>
        Task<ResponseDto<List<VehicleDetailsDto>>> GetAllVehiclesAsync(int userId);
    }
}
