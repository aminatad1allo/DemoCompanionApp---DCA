using DemoCompanion.Api.Entities;
using DemoCompanion.Api.Mappers;
using DemoCompanion.Api.Repositories.Vehicle;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Services.Vehicle
{
    public class VehicleService : IVehicleService

    {
        private readonly IDatabaseVehicleRepository _databaseVehicleRepository;

        public VehicleService(IDatabaseVehicleRepository databaseVehicleRepository)
        {
            _databaseVehicleRepository = databaseVehicleRepository;
        }

        public async Task<ResponseDto<VehicleDetailsDto>> CreateVehicleAsync(int userId, VehicleDto vehicleDto)
        {
            try
            {
                var vehicle = new Entities.Vehicle
                {
                    DeviceName = vehicleDto.DeviceName,
                    LicensePlate = vehicleDto.LicensePlate, 
                    IsBlocked = false, 
                    UserId = userId ,
                    Description = vehicleDto.Description
                };
                await _databaseVehicleRepository.Add(vehicle);

                var savedVehicle = await _databaseVehicleRepository.GetByIdAsync(vehicle.VehicleId);
                if (savedVehicle is null)
                {
                    return new ResponseDto<VehicleDetailsDto>
                    {
                        Success = false,
                        Message = "Wagen niet gevonden.",
                        Data = null
                    };
                }
                var VehicleDetails = savedVehicle.ToVehicleDetailsDto();

                    return new ResponseDto<VehicleDetailsDto>
                    {
                        Success = true,
                        Message = "Wagen succesvol aangemaakt.",
                        Data = VehicleDetails
                    };
             
            }
            catch (Exception ex)
            {
                return new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = $"Fout tijdens aanmaken wagen: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<ResponseDto<List<Entities.Vehicle>>> GetAllVehicles(int userId)
        {
            var response = new ResponseDto<List<Entities.Vehicle>>();

            try
            {
                var vehicles = await _databaseVehicleRepository.GetAllVehiclesAsync(userId);

                response.Data = vehicles.ToList();
                response.Success = true;
                response.Message = "Voertuigen succesvol opgehaald.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Fout bij ophalen voertuigen: {ex.Message}";
                response.Data = null;
            }

            return response;
        }


        public async Task<ResponseDto<VehicleDetailsDto>> GetVehicle(int vehicleId)
        {
            var vehicle = await _databaseVehicleRepository.GetByIdAsync(vehicleId);
            if (vehicle is null)
            {
                return new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = $"Wagen met id {vehicleId} is niet gevonden.",
                    Data = null
                };
            }

            var VehicleDetails = vehicle.ToVehicleDetailsDto();

            return new ResponseDto<VehicleDetailsDto>
            {
                Success = true,
                Message = "Wagen succesvol opgehaald.",
                Data = VehicleDetails
            };
        }

        public async Task<ResponseDto<VehicleDetailsDto>> UpdateVehicleAsync(int vehicleId, VehicleDto VehicleDto)
        {
            var vehicle = await _databaseVehicleRepository.GetByIdAsync(vehicleId);

            if (vehicle == null)
            {
                return new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = "Rit niet gevonden."
                };
            }

            VehicleDto.ApplyDtoToEntity(vehicle);

            await _databaseVehicleRepository.Update(vehicle);

            return new ResponseDto<VehicleDetailsDto>
            {
                Success = true,
                Message = "Rit bijgewerkt.",
                Data = vehicle.ToVehicleDetailsDto()
            };
        }

        public async Task<ResponseDto<List<Entities.Vehicle>>> GetOnlineVehicleAsync(int userId)
        {
            var response = new ResponseDto<List<Entities.Vehicle>>();

            try
            {
                var vehicles = await _databaseVehicleRepository.GetOnlineVehicleAsync(userId);

                response.Data = vehicles.ToList();
                response.Success = true;
                response.Message = "Voertuigen succesvol opgehaald.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Fout bij ophalen voertuigen: {ex.Message}";
                response.Data = null;
            }

            return response;
        }
    }
}
