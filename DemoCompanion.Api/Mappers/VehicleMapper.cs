using DemoCompanion.Api.Entities;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Mappers
{
    public static class VehicleMapper
    {
        public static VehicleDetailsDto ToVehicleDetailsDto(this Vehicle vehicle) => new VehicleDetailsDto
        {
            VehicleId = vehicle.VehicleId,
            DeviceName = vehicle.DeviceName,
            LicensePlate = vehicle.LicensePlate, 
            UserId = vehicle.UserId,
            Description = vehicle.Description,
            IsOnline = vehicle.IsOnline

        };
        public static void ApplyDtoToEntity(this VehicleDto vehicleDto, Vehicle vehicle)
        {
            if (vehicleDto.DeviceName != null)
                vehicle.DeviceName = vehicleDto.DeviceName;

            if (vehicleDto.LicensePlate != null)
                vehicle.LicensePlate = vehicleDto.LicensePlate;

            if (vehicleDto.IsBlocked.HasValue)
                vehicle.IsBlocked = vehicleDto.IsBlocked.Value;

            if (vehicleDto.IsOnline.HasValue)
                vehicle.IsOnline = vehicleDto.IsOnline.Value;

            if (vehicleDto.Description != null)
                vehicle.Description = vehicleDto.Description;
            //vehicle.DeviceName = vehicleDto.DeviceName;
            //vehicle.LicensePlate = vehicleDto.LicensePlate;
            //vehicle.IsBlocked = vehicleDto.IsBlocked;
            //vehicle.IsOnline = vehicleDto.IsOnline;
            //vehicle.Description = vehicleDto.Description;
        }

    }
}
