
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Vehicle;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;
using System.Collections.ObjectModel;


namespace DemoCompanion.App.ViewModel.Vehicle
{

    /// <summary>
    /// ViewModel for managing vehicles: create, update, load, and form state.
    /// </summary>
    public sealed partial class VehicleViewModel: ObservableObject
    {
        private readonly IVehicleService _vehicleService;
        private readonly IVehicleBuilderService _vehicleBuilder;
        private readonly IVehicleSectionBuilder _vehicleSectionBuilder;
        private readonly ISessionService _sessionService;
        private readonly IDialogService _dialogService;


        /// <summary>
        /// Constructor injecting required services.
        /// </summary>
        public VehicleViewModel(
            IVehicleService vehicleService,
            IVehicleBuilderService vehicleBuilderService,
            IVehicleSectionBuilder vehicleSectionBuilder,
            ISessionService sessionService,
            IDialogService dialogService)
        {
            _vehicleService = vehicleService;
            _vehicleBuilder = vehicleBuilderService;
            _vehicleSectionBuilder = vehicleSectionBuilder;
            _sessionService = sessionService;
            _dialogService = dialogService;
        }

        // Form fields bound to UI
        [ObservableProperty] private string? licensePlate;
        [ObservableProperty] private string? deviceName;
        [ObservableProperty] private string? description;
        [ObservableProperty] private bool isBlocked;
    

        public event Action? VehicleSaved;

        // Selected vehicle for editing
        [ObservableProperty] private VehicleDetailsDto? selectedVehicle;
        [ObservableProperty] private VehicleSection? selectedVehicleSection;

        // Visibility of form buttons
        [ObservableProperty] private bool isModalVisible;
        [ObservableProperty] private bool isEditingVehicle;

        // List of all vehicles displayed
        public ObservableCollection<VehicleSection> Vehicle { get; } = new();
        [ObservableProperty] private string? vehicleFormTitle = "Wagen aanmaken";
        [ObservableProperty] private bool isLoading;
        public bool IsSaveVisible => !IsEditingVehicle;
        public bool IsUpdateVisible => IsEditingVehicle;

        /// <summary>
        /// Saves a new vehicle to the backend.
        /// </summary>
        [RelayCommand]
        public async Task SaveVehicleAsync()
        {

            if (IsLoading) return;

            IsLoading = true;
            try
            {

                if (string.IsNullOrWhiteSpace(licensePlate) ||
       string.IsNullOrWhiteSpace(deviceName))
                {
                    await _dialogService.ShowAlertAsync("Wagen onvolledig", "Alle velden zijn verplicht, behalve de opmerking.", "Ok");

                    return;
                }

                LicensePlate = LicensePlate?.ToUpperInvariant();
                var userId = _sessionService.UserId;
                if (userId is null)
                    return;

                var vehcile = _vehicleBuilder.BuildVehicle(this);
                var response = await _vehicleService.SaveVehicleAsync(userId.Value, vehcile);


                if (response.Success && response.Data is not null)
                {
                    Vehicle.Add(_vehicleSectionBuilder.Build(response.Data));

                    VehicleSaved?.Invoke();
                    ResetForm();
                }
                else
                {
                    await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Kon de rit niet opslaan.", "Ok");
                }
            }
            catch (Exception ex)
            {
                await _dialogService.ShowAlertAsync("Fout", $"Er ging iets mis: {ex.Message}", "Ok");
            }
            finally
            {
                IsLoading = false;
            }

        }

        /// <summary>
        /// Loads selected vehicle data into form for editing.
        /// </summary>
        [RelayCommand]
        public async Task SelectVehicleAsync(VehicleSection vehicleSection)
        {
            if (vehicleSection == null) return;
              SelectedVehicleSection = vehicleSection;
           
            var response = await _vehicleService.GetVehicleAsync(vehicleSection.VehicleId);

            if (response.Success && response.Data is not null)
            {
                SelectedVehicle = response.Data;

                LicensePlate = response.Data.LicensePlate;
                DeviceName = response.Data.DeviceName;
                Description = response.Data.Description;

                IsEditingVehicle = true;
                VehicleFormTitle = "Wagen wijzigen";
                IsModalVisible = true;
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Wagen niet gevonden.", "Ok");
            }

        }


        /// <summary>
        /// Updates an existing vehicle with new data.
        /// </summary>
        [RelayCommand]
        public async Task UpdateVehicleAsync()
        {
            LicensePlate = LicensePlate?.ToUpperInvariant();

            var vehicleDto = _vehicleBuilder.BuildVehicle(this);

            var response = await _vehicleService.UpdateVehicleAsync(SelectedVehicle.VehicleId, vehicleDto);
            if (response.Success)
            {
                await _dialogService.ShowAlertAsync("Succes", "Wagen bijgewerkt.", "Ok");

                //var originalVehicle = Vehicle.FirstOrDefault(t => t.VehicleId == SelectedVehicle.VehicleId);

                var originalVehicle = Vehicle.FirstOrDefault(t => t.VehicleId == SelectedVehicleSection?.VehicleId);

                if (originalVehicle != null && response.Data is not null)
                {
                    var updatedTrip = _vehicleSectionBuilder.Build(response.Data);

                    var index = Vehicle.IndexOf(originalVehicle);
                    Vehicle[index] = updatedTrip;

                }
                
                VehicleSaved?.Invoke();
                ResetForm();
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Rit kon niet worden bijgewerkt.", "Ok");
            }
        }


        /// <summary>
        /// Loads all vehicles for the current user.
        /// </summary>
        [RelayCommand]
        public async Task LoadVehiclesAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            try
            {
                var userId = _sessionService.UserId;
            if (userId is null)
                return;

            var response = await _vehicleService.GetAllVehiclesAsync(userId.Value);

            if (response.Success && response.Data is not null)
            {
                Vehicle.Clear();
                foreach (var vehicle in response.Data)
                {
                    Vehicle.Add(_vehicleSectionBuilder.Build(vehicle));
                }
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Voertuigen konden niet worden geladen.", "Ok");
            }
            }
    finally
    {
        IsLoading = false;
    }

        }

        /// <summary>
        /// Updates form title and button visibility when editing toggles.
        /// </summary>
        partial void OnIsEditingVehicleChanged(bool value)
        {
            VehicleFormTitle = value ? "Wagen wijzigen" : "Wagen aanmaken";
            OnPropertyChanged(nameof(IsSaveVisible));
            OnPropertyChanged(nameof(IsUpdateVisible));
        }

        /// <summary>
        /// Resets form fields to default values.
        /// </summary>
        public void ResetForm()
        {
            LicensePlate = string.Empty;
            DeviceName = string.Empty;
            Description = string.Empty;
            IsEditingVehicle = false;

        }
    }
}
