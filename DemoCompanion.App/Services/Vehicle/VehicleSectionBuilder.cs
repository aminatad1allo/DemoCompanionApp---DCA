using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.App.Services.Vehicle
{
    /// <summary>
    /// Builds a VehicleSection model from VehicleDetailsDto for UI display.
    /// </summary>
    public class VehicleSectionBuilder : IVehicleSectionBuilder
    {
        /// <summary>
        /// Maps a VehicleDetailsDto received from the backend into a VehicleSection used by the UI.
        /// </summary>
        /// <param name="vehicleDetailsDto">The detailed vehicle data to convert.</param>
        /// <returns>A VehicleSection ready for list or overview display.</returns>
        public VehicleSection Build(VehicleDetailsDto vehicleDetailsDto)
        {
            return new VehicleSection
            {
                VehicleId = vehicleDetailsDto.VehicleId,
                LicensePlate = vehicleDetailsDto.LicensePlate,
                DeviceName = vehicleDetailsDto.DeviceName,
                Description = vehicleDetailsDto.Description
            };
        }
    }
}
