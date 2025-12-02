using DemoCompanion.Models.DTOs;
using System.Net.Http.Json;


namespace DemoCompanion.App.Services.Vehicle
{
    /// <summary>
    /// Handles vehicle-related API calls such as create, update, fetch and list.
    /// </summary>
    public class VehicleService : IVehicleService
    {
        private readonly HttpClient _httpClient;

        /// <summary>
        /// Initializes the VehicleService with a named HttpClient.
        /// </summary>
        public VehicleService(IHttpClientFactory httpClientFactory)

        {
            _httpClient = httpClientFactory.CreateClient("ApiClient");
        }

        /// <summary>
        /// Retrieves details for a specific vehicle by ID.
        /// </summary>
        public async Task<ResponseDto<VehicleDetailsDto>> GetVehicleAsync(int vehicleId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Vehicle/GetVehicle/{vehicleId}");
             

                var result = await response.Content.ReadFromJsonAsync<ResponseDto<VehicleDetailsDto>>();

                return result ?? new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = "Onbekende fout: lege response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = $"Fout bij ophalen wagen: {ex.Message}",
                    Data = null
                }; ;
            }
        }

        /// <summary>
        /// Retrieves all online vehicles for a specific user.
        /// </summary>
        public async Task<ResponseDto<List<VehicleDetailsDto>>> GetOnlineVehicleAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Vehicle/GetOnlineVehicle/{userId}");


                var result = await response.Content.ReadFromJsonAsync<ResponseDto<List<VehicleDetailsDto>>>();

                return result ?? new ResponseDto<List<VehicleDetailsDto>>
                {
                    Success = false,
                    Message = "Onbekende fout: lege response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<List<VehicleDetailsDto>>
                {
                    Success = false,
                    Message = $"Fout bij ophalen wagens: {ex.Message}",
                    Data = null
                }; ;
            }
        }


        /// <summary>
        /// Retrieves all vehicles linked to a user.
        /// </summary>
        public async Task<ResponseDto<List<VehicleDetailsDto>>> GetAllVehiclesAsync(int userId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"Vehicle/GetAllVehicles/{userId}");


                var result = await response.Content.ReadFromJsonAsync<ResponseDto<List<VehicleDetailsDto>>>();

                return result ?? new ResponseDto<List<VehicleDetailsDto>>
                {
                    Success = false,
                    Message = "Onbekende fout: lege response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<List<VehicleDetailsDto>>
                {
                    Success = false,
                    Message = $"Fout bij ophalen wagens: {ex.Message}",
                    Data = null
                }; ;
            }
        }

        /// <summary>
        /// Saves a new vehicle for a user by sending it to the backend.
        /// </summary>
        public async Task<ResponseDto<VehicleDetailsDto>> SaveVehicleAsync(int userId, VehicleDto vehicleDto)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync($"Vehicle/CreateVehicle/{userId}", vehicleDto);

                var responseDto = await response.Content.ReadFromJsonAsync<ResponseDto<VehicleDetailsDto>>();

                return responseDto ?? new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response van server.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = $"Uitzondering tijdens opslaan: {ex.Message}",
                    Data = null
                };
            }
        }

        /// <summary>
        /// Updates an existing vehicle with new data.
        /// </summary>
        public async Task<ResponseDto<VehicleDetailsDto>> UpdateVehicleAsync(int vehicleId, VehicleDto vehicleDto)
        {
            try
            {
                var response = await _httpClient.PatchAsJsonAsync($"Vehicle/UpdateVehicle/{vehicleId}", vehicleDto);

                var result = await response.Content.ReadFromJsonAsync<ResponseDto<VehicleDetailsDto>>();

                return result ?? new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = "Geen geldige response.",
                    Data = null
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<VehicleDetailsDto>
                {
                    Success = false,
                    Message = $"Fout bij bijwerken: {ex.Message}",
                    Data = null
                };
            }
        }
    }
}
