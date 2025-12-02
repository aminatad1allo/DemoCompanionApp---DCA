using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.App.Services.Vehicle
{
    /// <summary>
    /// Builds a VehicleSection model from detailed vehicle data.
    /// </summary>
    public interface IVehicleSectionBuilder
    {
        /// <summary>
        /// Converts a VehicleDetailsDto into a VehicleSection for UI display.
        /// </summary>
        /// <param name="vehicleDetailsDto">The detailed vehicle data from the backend.</param>
        /// <returns>A VehicleSection ready to be shown in lists or forms.</returns>
        VehicleSection Build(VehicleDetailsDto vehicleDetailsDto);
    }
}
