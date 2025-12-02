
using DemoCompanion.App.ViewModel.Vehicle;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.Vehicle
{
    /// <summary>
    /// Builds VehicleDto objects from the VehicleViewModel data for API submission.
    /// </summary>
    public class VehicleBuilderService : IVehicleBuilderService
    {
        /// <summary>
        /// Creates a VehicleDto based on the current state of the VehicleViewModel.
        /// </summary>
        /// <param name="vehicleViewModel">The view model containing form data.</param>
        /// <returns>A VehicleDto ready to send to the backend.</returns>
        public VehicleDto BuildVehicle(VehicleViewModel vehicleViewModel)
        {
            return new VehicleDto
            {
                LicensePlate = vehicleViewModel.LicensePlate,
                DeviceName = vehicleViewModel.DeviceName,
                IsBlocked = vehicleViewModel.IsBlocked,
                Description = vehicleViewModel.Description

            };
        }
    }
}
