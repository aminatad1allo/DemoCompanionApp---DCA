using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.Api.Services.Trip
{
    public interface ITripService
    {
        Task<ResponseDto<List<TripDetailsDto>>> GetAllTrips(int userId);
        Task<ResponseDto<TripDetailsDto>> GetTrip(int tripId);
        Task<ResponseDto<TripDetailsDto>> CreateTripAsync(TripDto tripDto);
        Task<ResponseDto<TripDetailsDto>> UpdateTripAsync(int tripId, TripDto tripDto);
        Task<ResponseDto<TripDetailsDto>> SimulateSendingTripAsync(int tripId);
        Task<ResponseDto<TripDetailsDto>> UpdateTripStatusAsync(int tripId, TripStatusDto newStatus);
    }
}