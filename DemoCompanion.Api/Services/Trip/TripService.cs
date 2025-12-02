using DemoCompanion.Api.Mappers;
using DemoCompanion.Api.Repositories.Trip;
using DemoCompanion.Api.Repositories.Vehicle;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.Api.Services.Trip
{
    public class TripService : ITripService
    {
        private readonly IDatabaseTripRepository _databaseTripRepository;
        private readonly IDatabaseVehicleRepository _databaseVehicleRepository;
        private readonly IServiceScopeFactory _scopeFactory;

        public TripService(IDatabaseTripRepository databaseTripRepository, IDatabaseVehicleRepository databaseVehicleRepository, IServiceScopeFactory scopeFactory)
        {
            _databaseTripRepository = databaseTripRepository;
            _databaseVehicleRepository = databaseVehicleRepository;
            _scopeFactory = scopeFactory;
        }

        public async Task<ResponseDto<List<TripDetailsDto>>> GetAllTrips(int userId)
        {
            var response = new ResponseDto<List<TripDetailsDto>>();

            try
            {
                var tripEntities = await _databaseTripRepository.GetAllTripsAsync(userId);

                response.Data = tripEntities
              .Select(t => TripMapper.ToModel(t, t.Vehicle != null
                  ? new TripVehicleDto
                  {
                      LicensePlate = t.Vehicle.LicensePlate,
                      DeviceName = t.Vehicle.LicensePlate
                  }
                  : null))
              .ToList();

                //response.Data = trips;
                response.Success = true;
                response.Message = "Ritten zijn succesvol opgehaald.";
            }
            catch (Exception ex)
            {
                response.Success = false;
                response.Message = $"Fout bij ophalen van de ritten: {ex.Message}";
                response.Data = null;
            }

            return response;
        }

        public async Task<ResponseDto<TripDetailsDto>> GetTrip(int tripId)
        {
            var trip = await _databaseTripRepository.GetByIdAsync(tripId);
            if (trip is null)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Rit met id {tripId} is niet gevonden.",
                    Data = null
                };
            }

            var tripDetails = trip.ToModel();

            return new ResponseDto<TripDetailsDto>
            {
                Success = true,
                Message = "Rit succesvol opgehaald.",
                Data = tripDetails
            };
        }

        public async Task<ResponseDto<TripDetailsDto>> CreateTripAsync(TripDto tripDto)
        {
            try
            {
                var trip = new Entities.Trip
                {
                    UserId = tripDto.UserId!.Value,
                    VehicleId = tripDto.VehicleId!.Value,
                    PickupDateTime = tripDto.PickupDateTime!.Value,
                    PickupStreet = tripDto.PickupStreet!,
                    PickupHousenumber = tripDto.PickupHousenumber!.Value,
                    PickupHousenumberAdd = tripDto.PickupHousenumberAdd,
                    PickupPostalcode = tripDto.PickupPostalcode!,
                    PickupCity = tripDto.PickupCity!,
                    DropoffDateTime = tripDto.DropoffDateTime!.Value,
                    DropoffStreet = tripDto.DropoffStreet!,
                    DropoffHousenumber = tripDto.DropoffHousenumber!.Value,
                    DropoffHousenumberAdd = tripDto.DropoffHousenumberAdd,
                    DropoffPostalcode = tripDto.DropoffPostalcode!,
                    DropoffCity = tripDto.DropoffCity!,
                    PaymentType = tripDto.PaymentType!.Value,
                    CustomerAmount = tripDto.CustomerAmount!.Value
                };

                await _databaseTripRepository.Add(trip);

                var savedTrip = await _databaseTripRepository.GetByIdAsync(trip.TripId);

                if (savedTrip is null)
                {
                    return new ResponseDto<TripDetailsDto>
                    {
                        Success = false,
                        Message = "Rit niet gevonden.",
                        Data = null
                    };
                }

                var vehicle = await _databaseVehicleRepository.GetByIdAsync(savedTrip.VehicleId);

                var tripDetails = savedTrip.ToModel();

                tripDetails.Vehicle = vehicle is not null
                    ? new TripVehicleDto
                    {
                        LicensePlate = vehicle.LicensePlate,
                        DeviceName = vehicle.DeviceName,
                    }
                    : null;
                return new ResponseDto<TripDetailsDto>
                {
                    Success = true,
                    Message = "Rit succesvol aangemaakt.",
                    Data = tripDetails
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Fout tijdens aanmaken rit: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<ResponseDto<TripDetailsDto>> UpdateTripAsync(int tripId, TripDto tripDto)
        {
            var trip = await _databaseTripRepository.GetByIdAsync(tripId);

            if (trip == null)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Rit niet gevonden."
                };
            }

            tripDto.ApplyDtoToEntity(trip);

            await _databaseTripRepository.Update(trip);

            var updatedTrip = await _databaseTripRepository.GetByIdAsync(tripId);
            if (updatedTrip == null)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Bijgewerkte rit niet gevonden.",
                    Data = null
                };
            }

            var vehicle = await _databaseVehicleRepository.GetByIdAsync(updatedTrip.VehicleId);

            var tripDetails = updatedTrip.ToModel();

            tripDetails.Vehicle = vehicle is not null
                ? new TripVehicleDto
                {
                    LicensePlate = vehicle.LicensePlate,
                    DeviceName = vehicle.DeviceName
                }

                : null;

            return new ResponseDto<TripDetailsDto>
            {
                Success = true,
                Message = "Rit bijgewerkt.",
                Data = tripDetails
            };
        }

        public async Task<ResponseDto<TripDetailsDto>> SimulateSendingTripAsync(int tripId)
        {
            var trip = await _databaseTripRepository.GetByIdAsync(tripId);
            if (trip == null)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Rit niet gevonden."
                };
            }

            trip.TripStatus = Status.Uitgegeven;
            await _databaseTripRepository.Update(trip);

            var vehicle = await _databaseVehicleRepository.GetByIdAsync(trip.VehicleId);

            var tripDetails = trip.ToModel();
            tripDetails.Vehicle = vehicle is not null
                ? new TripVehicleDto
                {
                    LicensePlate = vehicle.LicensePlate,
                    DeviceName = vehicle.DeviceName
                }
                : null;

            _ = Task.Run(async () =>
            {
                await Task.Delay(TimeSpan.FromSeconds(15));

                using var scope = _scopeFactory.CreateScope();
                var scopedRepo = scope.ServiceProvider.GetRequiredService<IDatabaseTripRepository>();

                var updatedTrip = await scopedRepo.GetByIdAsync(tripId);
                if (updatedTrip != null)
                {
                    var random = new Random();
                    bool bevestigt = random.Next(0, 2) == 1;

                    updatedTrip.TripStatus = bevestigt ? Status.Bevestigd : Status.Geweigerd;
                    await scopedRepo.Update(updatedTrip);
                }
            });

            return new ResponseDto<TripDetailsDto>
            {
                Success = true,
                Message = "Rit uitgegeven en wordt nu verwerkt.",
                Data = tripDetails
            };
        }

        public async Task<ResponseDto<TripDetailsDto>> UpdateTripStatusAsync(int tripId, TripStatusDto newStatus)
        {
            var trip = await _databaseTripRepository.GetByIdAsync(tripId);
            if (trip == null)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Rit niet gevonden."
                };
            }

            // Eventueel: hier kun je valideren of deze transitie toegestaan is
            trip.TripStatus = newStatus.TripStatus;
            await _databaseTripRepository.Update(trip);

            var vehicle = await _databaseVehicleRepository.GetByIdAsync(trip.VehicleId);

            var tripDetails = trip.ToModel();
            tripDetails.Vehicle = vehicle is not null
                ? new TripVehicleDto
                {
                    LicensePlate = vehicle.LicensePlate,
                    DeviceName = vehicle.DeviceName
                }
                : null;

            return new ResponseDto<TripDetailsDto>
            {
                Success = true,
                Message = $"Ritstatus gewijzigd naar '{newStatus.TripStatus}'.",
                Data = tripDetails
            };
        }
    }
}