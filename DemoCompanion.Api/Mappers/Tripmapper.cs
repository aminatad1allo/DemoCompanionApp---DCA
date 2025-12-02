using DemoCompanion.Api.Entities;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.Api.Mappers
{
    public static class TripMapper
    {
        public static TripDetailsDto ToModel(this Trip trip, TripVehicleDto? vehicle = null) => new TripDetailsDto
        {
            TripId = trip.TripId,
            UserId = trip.UserId,
            VehicleId = trip.VehicleId,
            PickupDateTime = trip.PickupDateTime,
            PickupStreet = trip.PickupStreet,
            PickupHousenumber = trip.PickupHousenumber,
            PickupHousenumberAdd = trip.PickupHousenumberAdd,
            PickupPostalcode = trip.PickupPostalcode,
            PickupCity = trip.PickupCity,
            DropoffDateTime = trip.DropoffDateTime,
            DropoffStreet = trip.DropoffStreet,
            DropoffHousenumber = trip.DropoffHousenumber,
            DropoffHousenumberAdd = trip.DropoffHousenumberAdd,
            DropoffPostalcode = trip.DropoffPostalcode,
            DropoffCity = trip.DropoffCity,
            PaymentType = trip.PaymentType,
            TripStatus = trip.TripStatus,
            CustomerAmount = trip.CustomerAmount,
            Vehicle = vehicle,
            
        };

        public static void ApplyDtoToEntity(this TripDto tripDto, Trip trip)
        {

            if (tripDto.UserId.HasValue)
                trip.UserId = tripDto.UserId.Value;

            if (tripDto.VehicleId.HasValue)
                trip.VehicleId = tripDto.VehicleId.Value;

            if (tripDto.PickupDateTime.HasValue)
                trip.PickupDateTime = tripDto.PickupDateTime.Value;

            if (!string.IsNullOrEmpty(tripDto.PickupStreet))
                trip.PickupStreet = tripDto.PickupStreet;

            if (tripDto.PickupHousenumber.HasValue)
                trip.PickupHousenumber = tripDto.PickupHousenumber.Value;

            if (!string.IsNullOrEmpty(tripDto.PickupHousenumberAdd))
                trip.PickupHousenumberAdd = tripDto.PickupHousenumberAdd;

            if (!string.IsNullOrEmpty(tripDto.PickupPostalcode))
                trip.PickupPostalcode = tripDto.PickupPostalcode;

            if (!string.IsNullOrEmpty(tripDto.PickupCity))
                trip.PickupCity = tripDto.PickupCity;

            if (tripDto.DropoffDateTime.HasValue)
                trip.DropoffDateTime = tripDto.DropoffDateTime.Value;

            if (!string.IsNullOrEmpty(tripDto.DropoffStreet))
                trip.DropoffStreet = tripDto.DropoffStreet;

            if (tripDto.DropoffHousenumber.HasValue)
                trip.DropoffHousenumber = tripDto.DropoffHousenumber.Value;

            if (!string.IsNullOrEmpty(tripDto.DropoffHousenumberAdd))
                trip.DropoffHousenumberAdd = tripDto.DropoffHousenumberAdd;

            if (!string.IsNullOrEmpty(tripDto.DropoffPostalcode))
                trip.DropoffPostalcode = tripDto.DropoffPostalcode;

            if (!string.IsNullOrEmpty(tripDto.DropoffCity))
                trip.DropoffCity = tripDto.DropoffCity;

            if (tripDto.PaymentType.HasValue)
                trip.PaymentType = tripDto.PaymentType.Value;

            if (tripDto.CustomerAmount.HasValue)
                trip.CustomerAmount = tripDto.CustomerAmount.Value;
        }

    }
}
