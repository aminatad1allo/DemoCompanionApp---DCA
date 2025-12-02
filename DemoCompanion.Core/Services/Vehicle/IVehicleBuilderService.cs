using DemoCompanion.App.ViewModel.Vehicle;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.Vehicle
{

    /// <summary>
    /// Builds Vehicle DTOs from the VehicleViewModel data.
    /// </summary>
    public interface IVehicleBuilderService
    {
        /// <summary>
        /// Creates a VehicleDto based on the current state of the VehicleViewModel.
        /// </summary>
        /// <param name="vehicleViewModel">The view model containing vehicle form data.</param>
        /// <returns>A VehicleDto ready for backend submission.</returns>
        VehicleDto BuildVehicle(VehicleViewModel vehicleViewModel);
    }
}
