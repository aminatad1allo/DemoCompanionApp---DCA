using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Services.Vehicle
{
    public interface IVehicleService
    {
        Task<ResponseDto<List<Entities.Vehicle>>> GetAllVehicles(int userId);
        Task<ResponseDto<VehicleDetailsDto>> GetVehicle(int vehicleId);
        Task<ResponseDto<VehicleDetailsDto>> CreateVehicleAsync(int userId, VehicleDto vehicleDto);
        Task<ResponseDto<VehicleDetailsDto>> UpdateVehicleAsync(int vehicleId, VehicleDto vehicleDto);
        Task<ResponseDto<List<Entities.Vehicle>>> GetOnlineVehicleAsync(int userId);
    }
}
