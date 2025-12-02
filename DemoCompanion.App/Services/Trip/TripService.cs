using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;
using System.Net.Http.Json;

namespace DemoCompanionApp.Services.Trip
{
    /// <summary>
    /// Handles trip-related API calls such as create, update, fetch, issue, and recall.
    /// </summary>
    public class TripService : ITripService
    {
        private readonly HttpClient _httpClient;


        /// <summary>
        /// Initializes the TripService with a named HttpClient.
        /// </summary>
        public TripService(IHttpClientFactory httpClientFactory)

        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        /// <summary>
        /// Saves a new trip by sending it to the backend API.
        /// </summary>
        public async Task<ResponseDto<TripDetailsDto>> SaveTripAsync(TripDto createTripDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("Trip", createTripDto);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<TripDetailsDto>>();

                return responseDto ?? new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens opslaan: {ex.Message}",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Retrieves all trips for a specific user.
        /// </summary>
        public async Task<ResponseDto<List<TripDetailsDto>>> GetAllTrips(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Trip/GetAllTrips/{userId}");
                var result = await response.Content.ReadFromJsonAsync<ResponseDto<List<TripDetailsDto>>>();

                return result ?? new ResponseDto<List<TripDetailsDto>>
                {
                    Success = false,
                    Message = "Onbekende fout: lege response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<List<TripDetailsDto>>
                {
                    Success = false,
                    Message = $"Fout bij ophalen wagens: {ex.Message}",
                    Data = null
                }; ;
            }
        }

        /// <summary>
        /// Retrieves the details of a specific trip by ID.
        /// </summary>
        public async Task<ResponseDto<TripDetailsDto>> GetTripAsync(int tripId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Trip/GetTrip/{tripId}");

                var result = await response.Content.ReadFromJsonAsync<ResponseDto<TripDetailsDto>>();

                return result ?? new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Onbekende fout: lege response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Fout bij ophalen rit: {ex.Message}",
                    Data = null
                }; ;
            }
        }

        /// <summary>
        /// Updates an existing trip with new data.
        /// </summary>
        public async Task<ResponseDto<TripDetailsDto>> UpdateTripAsync(int tripId, TripDto tripDto)
        {
            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"Trip/UpdateTrip/{tripId}", tripDto);

                var result = await response.Content.ReadFromJsonAsync<ResponseDto<TripDetailsDto>>();

                return result ?? new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Fout bij bijwerken: {ex.Message}",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Simulates dispatching (issuing) a trip to a vehicle.
        /// </summary>
        public async Task<ResponseDto<TripDetailsDto>> SimulateSendingTrip(int tripId)
        {
            try
            {
                var response = await _httpClient.PostAsync($"Trip/SimulateSendingTrip/{tripId}", content: null);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<TripDetailsDto>>();

                return responseDto ?? new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens het uitgeven van de rit: {ex.Message}",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Recalls a trip, changing its status back to planned.
        /// </summary>
        public async Task<ResponseDto<TripDetailsDto>> RecallTripAsync(int tripId)
        {
            var statusDto = new TripStatusDto
            {
                TripStatus = (int)Status.Gepland
            };

            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"Trip/UpdateStatus/{tripId}", statusDto);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<TripDetailsDto>>();

                return responseDto ?? new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<TripDetailsDto>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens het terghalen van de rit: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}