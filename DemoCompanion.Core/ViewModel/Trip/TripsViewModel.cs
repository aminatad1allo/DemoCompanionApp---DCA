using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Trip;
using DemoCompanion.App.Services.Vehicle;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;
using DemoCompanionApp.Services.Trip;
using System.Collections.ObjectModel;

namespace DemoCompanion.App.ViewModel.Trip
{
    /// <summary>
    /// ViewModel that manages trips: create, update, issue, recall, list, and form state.
    /// </summary>
    public sealed partial class TripsViewModel : ObservableObject

    { // Services and timers
        private readonly ITripService _tripService;
        private readonly ITripBuilderService _tripBuilder;
        private readonly ITripSectionBuilder _tripSectionBuilder;
        private readonly Timer _refreshTimer;
        private readonly Timer _tripRefreshTimer;

        private readonly IVehicleService _vehicleService;
        private readonly ISessionService _sessionService;
        private readonly IDialogService _dialogService;
        private readonly IMainThreadService _mainThreadService;
        private readonly ILogService _logService;


        // Constructor sets up services, enums and starts auto-refresh timers
        public TripsViewModel(ITripService tripService, 
            ITripBuilderService tripBuilder, 
            ITripSectionBuilder tripSectionBuilder, 
            IVehicleService vehicleService, 
            ISessionService sessionService, 
            IDialogService dialogService,
            IMainThreadService mainThreadService,
            ILogService logService)
        {
            _tripService = tripService;
            _tripBuilder = tripBuilder;
            _tripSectionBuilder = tripSectionBuilder;
            _vehicleService = vehicleService;
            _sessionService = sessionService;
            _dialogService = dialogService;
            _mainThreadService = mainThreadService;
            _logService = logService;

            PaymentTypes = Enum.GetValues(typeof(PaymentType)).Cast<PaymentType>().ToList();
            StatusTypes = Enum.GetValues(typeof(Status)).Cast<Status>().ToList();

            // Periodic refresh of vehicles and trips
            _refreshTimer = new Timer(async _ => await FetchOnlineVehiclesAsync(), null, TimeSpan.Zero, TimeSpan.FromSeconds(10));
            _tripRefreshTimer = new Timer(async _ => await FetchTripsAsync(), null, TimeSpan.Zero, TimeSpan.FromSeconds(10));

        }

        // Trip form fields (bound to UI)
        [ObservableProperty] private DateTime tripDate = DateTime.Today;
        [ObservableProperty] private TimeSpan pickupTime;
        [ObservableProperty] private string? pickupStreetAndNumber;
        [ObservableProperty] private string? pickupHousenumberAdd;
        [ObservableProperty] private string? pickupPostalcode;
        [ObservableProperty] private string? pickupCity;
        [ObservableProperty] private TimeSpan dropoffTime;
        [ObservableProperty] private string? dropoffStreetAndNumber;
        [ObservableProperty] private string? dropoffHousenumberAdd;
        [ObservableProperty] private string? dropoffPostalcode;
        [ObservableProperty] private string? dropoffCity;
        [ObservableProperty] private PaymentType selectedPaymentType;
        [ObservableProperty] private VehicleSection? selectedVehicle;
        [ObservableProperty] private bool isLoading;
        public int? UserId => _sessionService.UserId;

        public List<PaymentType> PaymentTypes { get; }
        [ObservableProperty] private decimal customerAmount;

        public List<Status> StatusTypes { get; }
        public DateTime PickupDateTime => tripDate.Date + pickupTime;
        public DateTime DropoffDateTime => tripDate.Date + dropoffTime;
        public string PickupStreet { get; private set; } = string.Empty;
        public int PickupHousenumber { get; private set; }
        public string DropoffStreet { get; private set; } = string.Empty;
        public int DropoffHousenumber { get; private set; }
        public int VehicleId => SelectedVehicle?.VehicleId ?? 0;

        public event Action? TripSaved;

        [ObservableProperty] private TripDetailsDto? selectedTrip;
        [ObservableProperty] private TripSection? selectedTripSection;


        [ObservableProperty] private bool isModalVisible;
        [ObservableProperty] private bool isEditingTrip;
        [ObservableProperty] private string tripFormTitle = "Rit aanmaken";

        public bool IsSaveVisible => !IsEditingTrip;
        public bool IsUpdateVisible => IsEditingTrip;

        public ObservableCollection<TripSection> Trips { get; } = new();
        public ObservableCollection<VehicleSection> OnlineVehicles { get; } = new();
        [ObservableProperty] private ObservableCollection<VehicleSection> availableVehicles = new();
        private bool _hasFetchedTripsOnce = false;
        private bool _hasFetchedVehiclesOnce = false;


        /// <summary>
        /// Fetches trips from the backend and updates list.
        /// </summary>
        private async Task FetchTripsAsync()
        {
            try
            {
                if (!_hasFetchedTripsOnce)
                    IsLoading = true;

                if (UserId is null)
                {
                    await _dialogService.ShowAlertAsync("Fout", "Geen gebruiker gevonden. Log opnieuw in.", "Ok");
                    return;
                }

                var response = await _tripService.GetAllTrips(UserId.Value);

                if (response.Success && response.Data is not null)
                {
                    var updatedTrips = response.Data
                        .Select(trip => _tripSectionBuilder.Build(trip))
                        .OrderBy(t => t.PickupDateTime)
                        .ToList();

                    await _mainThreadService.RunOnMainThreadAsync(() =>
                    {
                        Trips.Clear();
                        foreach (var trip in updatedTrips)
                            Trips.Add(trip);
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                _logService.Log($"[FOUT] Ritten ophalen: {ex.Message}");
            }
            finally
            {
                IsLoading = false;
                _hasFetchedTripsOnce = true;
            }
        }

        /// <summary>
        /// Helper: capitalizes first letter of string.
        /// </summary>
        private string? CapitalizeFirstLetter(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            input = input.Trim();
            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }

        /// <summary>
        /// Parses address input into street and number, strict format.
        /// </summary>
        private (string? Street, int Number, bool IsValid) ParseStreetAndNumberStrict(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return (string.Empty, 0, false);

            input = input.Trim();

            var match = System.Text.RegularExpressions.Regex.Match(input, @"^(.+)\s(\d+)$");

            if (match.Success)
            {
                var rawStreet = match.Groups[1].Value.Trim();
                var numberPart = match.Groups[2].Value.Trim();

                if (!int.TryParse(numberPart, out int number) || number == 0)
                    return (string.Empty, 0, false);

                var formattedStreet = CapitalizeFirstLetter(rawStreet);
                return (formattedStreet, number, true);
            }

            return (string.Empty, 0, false);
        }


        /// <summary>
        /// Validates address input via dialog warnings.
        /// </summary>
        private async Task<bool> TryValidateAddressAsync(
           string? input,
           string type,
           Action<string, int> onSuccess)
        {
            var (street, number, isValid) = ParseStreetAndNumberStrict(input);

            if (!isValid)
            {
                await _dialogService.ShowAlertAsync("Fout", $"Ongeldig {type}. Gebruik een geldig formaat zoals 'Straatnaam 123'.", "Ok");
                return false;
            }

            onSuccess(street!, number);
            return true;
        }


        /// <summary>
        /// Validates Dutch-style postal codes (e.g. 1234AB).
        /// </summary>
        private bool TryValidatePostalCode(ref string? postalCode, string type)
        {
            if (string.IsNullOrWhiteSpace(postalCode)) return false;

            postalCode = postalCode.Replace(" ", "").ToUpper();

            if (!System.Text.RegularExpressions.Regex.IsMatch(postalCode, @"^\d{4}[A-Z]{2}$"))
            {
                _dialogService.ShowAlertAsync("Fout", $"Ongeldige postcode voor het {type}. Gebruik een geldig formaat zoals '1234AB'", "Ok");
                return false;
            }

            return true;
        }

        /// <summary>
        /// Fetches online vehicles for trip assignment.
        /// </summary>
        private async Task FetchOnlineVehiclesAsync()
        {

            try
            {
                if (!_hasFetchedVehiclesOnce)
                    IsLoading = true;

             if (UserId is null)
                {
                    await _dialogService.ShowAlertAsync("Fout", "Geen gebruiker gevonden. Log opnieuw in.", "Ok");
                    return;
                }

                var response = await _vehicleService.GetOnlineVehicleAsync(UserId.Value);

                if (response.Success && response.Data is not null)
                {
                    var updatedList = response.Data
                        .Select(vehicle => new VehicleSection
                        {
                            VehicleId = vehicle.VehicleId,
                            LicensePlate = vehicle.LicensePlate,
                            Description = vehicle.Description,
                            DeviceName = vehicle.DeviceName
                        })
                        .ToList();

                    await _mainThreadService.RunOnMainThreadAsync(() =>
                    {
                        OnlineVehicles.Clear();
                        foreach (var vehicle in updatedList)
                            OnlineVehicles.Add(vehicle);
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                _logService.Log($"[FOUT] Online voertuigen ophalen: {ex.Message}");
            }
            finally
            {
                _hasFetchedVehiclesOnce = true;
                IsLoading = false;
            }
        }

        /// <summary>
        /// Saves a new trip after form validation.
        /// </summary>

        [RelayCommand]
        public async Task SaveTripAsync()
        {
            if (UserId is null)
            {
                await _dialogService.ShowAlertAsync("Fout", "Geen gebruiker gevonden. Log opnieuw in.", "Ok");
                return;
            }


            if (string.IsNullOrWhiteSpace(PickupStreetAndNumber) ||
       string.IsNullOrWhiteSpace(PickupPostalcode) ||
       string.IsNullOrWhiteSpace(PickupCity) ||
       string.IsNullOrWhiteSpace(DropoffStreetAndNumber) ||
       string.IsNullOrWhiteSpace(DropoffPostalcode) ||
       string.IsNullOrWhiteSpace(DropoffCity) ||
       SelectedVehicle == null)
            {
                await _dialogService.ShowAlertAsync("Rit onvolledig", "Alle velden zijn verplicht, behalve de huisnummertoevoeging.", "Ok");

                return;
            }

            if (!await TryValidateAddressAsync(PickupStreetAndNumber, "vertrekadres", (s, n) => { PickupStreet = s; PickupHousenumber = n; }))
                return;

            if (!await TryValidateAddressAsync(DropoffStreetAndNumber, "aankomstadres", (s, n) => { DropoffStreet = s; DropoffHousenumber = n; }))
                return;

            if (!TryValidatePostalCode(ref pickupPostalcode, "vertrekadres") ||
    !TryValidatePostalCode(ref dropoffPostalcode, "aankomstadres"))
                return;
            if (PickupDateTime < DateTime.Now)
            {
                await _dialogService.ShowAlertAsync("Fout", "De ophaaltijd mag niet in het verleden liggen.", "Ok");
                return;
            }

            if (DropoffDateTime < PickupDateTime)
            {
                await _dialogService.ShowAlertAsync("Fout", "De afzettijd mag niet voor de ophaaltijd liggen.", "Ok");
                return;
            }

            PickupPostalcode = PickupPostalcode?.ToUpper();
            DropoffPostalcode = DropoffPostalcode?.ToUpper();

            Console.WriteLine($" amount: {customerAmount}");
            var trip = _tripBuilder.BuildTrip(this);
            var response = await _tripService.SaveTripAsync(trip);
            Console.WriteLine($" amount: {customerAmount}");


            if (response.Success && response.Data is not null)
            {
                await _dialogService.ShowAlertAsync("Succes", "De rit is succesvol aangemaakt.", "Ok");
                var newTripSection = _tripSectionBuilder.Build(response.Data);
                Trips.Add(newTripSection);
                TripSaved?.Invoke();
                SortTrips();
                ResetForm();
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Kon de rit niet opslaan.", "Ok");
            }
        }


        /// <summary>
        /// Loads trip data into form for editing.
        /// </summary>
        [RelayCommand]
        public async Task SelectTripAsync(TripSection tripSection)
        {
            if (tripSection == null) return;
            await LoadAvailableVehiclesAsync();

            var response = await _tripService.GetTripAsync(tripSection.TripId);

            if (response.Success && response.Data is not null)
            {
                SelectedTrip = response.Data;
               
                TripDate = response.Data.PickupDateTime.Date;
                PickupTime = response.Data.PickupDateTime.TimeOfDay;
                DropoffTime = response.Data.DropoffDateTime.TimeOfDay;
                PickupStreetAndNumber = $"{response.Data.PickupStreet} {response.Data.PickupHousenumber}";
                PickupHousenumberAdd = response.Data.PickupHousenumberAdd;
                PickupPostalcode = response.Data.PickupPostalcode;
                PickupCity = response.Data.PickupCity;
                DropoffStreetAndNumber = $"{response.Data.DropoffStreet} {response.Data.DropoffHousenumber}";
                DropoffHousenumberAdd = response.Data.DropoffHousenumberAdd;
                DropoffPostalcode = response.Data.DropoffPostalcode;
                DropoffCity = response.Data.DropoffCity;
                SelectedPaymentType = response.Data.PaymentType;
                CustomerAmount = response.Data.CustomerAmount;


                IsEditingTrip = true;
                TripFormTitle = "Rit wijzigen";
                IsModalVisible = true;
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Rit niet gevonden.", "Ok");
            }
        }


        /// <summary>
        /// Updates an existing trip with new form data.
        /// </summary>
        [RelayCommand]
        public async Task UpdateTripAsync()
        {
            if (SelectedTrip == null)
            {
                await _dialogService.ShowAlertAsync("Fout", "Geen rit geselecteerd.", "Ok");
                return;
            }

            if (string.IsNullOrWhiteSpace(PickupStreetAndNumber) ||
         string.IsNullOrWhiteSpace(PickupPostalcode) ||
         string.IsNullOrWhiteSpace(PickupCity) ||
         string.IsNullOrWhiteSpace(DropoffStreetAndNumber) ||
         string.IsNullOrWhiteSpace(DropoffPostalcode) ||
         string.IsNullOrWhiteSpace(DropoffCity) ||
         SelectedVehicle == null)
            {
                await _dialogService.ShowAlertAsync("Rit onvolledig", "Alle velden zijn verplicht, behalve de huisnummertoevoeging.", "Ok");

                return;
            }

            if (!await TryValidateAddressAsync(PickupStreetAndNumber, "vertrekadres", (s, n) => { PickupStreet = s; PickupHousenumber = n; }))
                return;

            if (!await TryValidateAddressAsync(DropoffStreetAndNumber, "aankomstadres", (s, n) => { DropoffStreet = s; DropoffHousenumber = n; }))
                return;

            if (!TryValidatePostalCode(ref pickupPostalcode, "vertrekadres") ||
                !TryValidatePostalCode(ref dropoffPostalcode, "aankomstadres"))
                return;

            if (PickupDateTime < DateTime.Now)
            {
                await _dialogService.ShowAlertAsync("Fout", "De ophaaltijd mag niet in het verleden liggen.", "Ok");
                return;
            }

            if (DropoffDateTime < PickupDateTime)
            {
                await _dialogService.ShowAlertAsync("Fout", "De afzettijd mag niet voor de ophaaltijd liggen.", "Ok");
                return;
            }

            var tripDto = _tripBuilder.BuildTrip(this);

            var response = await _tripService.UpdateTripAsync(SelectedTrip.TripId, tripDto);
            if (response.Success)
            {
                await _dialogService.ShowAlertAsync("Succes", "Rit bijgewerkt.", "Ok");

                var originalTrip = Trips.FirstOrDefault(t => t.TripId == SelectedTrip.TripId);

                if (originalTrip != null && response.Data is not null)
                {
                    var updatedTrip = _tripSectionBuilder.Build(response.Data);

                    var index = Trips.IndexOf(originalTrip);
                    Trips[index] = updatedTrip;

                }
                SortTrips();
                TripSaved?.Invoke();
                ResetForm();
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Rit kon niet worden bijgewerkt.", "Ok");
            }
        }


        /// <summary>
        /// Issues (dispatches) a trip to a vehicle.
        /// </summary
        [RelayCommand]
        private async Task IssueTripAsync(TripSection trip)

        {
            var response = await _tripService.GetTripAsync(trip.TripId);

            if (!response.Success || response.Data is null)
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Kon rit niet ophalen.", "Ok");
                return;
            }

            var selectedTrip = response.Data;
           
            var matchingVehicle = OnlineVehicles.FirstOrDefault(v => v.VehicleId == selectedTrip.VehicleId);
            if (matchingVehicle == null)
            {
                await _dialogService.ShowAlertAsync("Niet mogelijk", "Deze wagen is momenteel niet online. Rit kan niet worden uitgegeven.", "Ok");
                return;
            }

            var sendResponse = await _tripService.SimulateSendingTrip(selectedTrip.TripId);
            if (sendResponse.Success && sendResponse.Data is not null)
            {
                var updatedTrip = sendResponse.Data;

                await _dialogService.ShowAlertAsync(
                    "Uitgegeven",
                    $"Rit is uitgegeven naar {updatedTrip.Vehicle?.LicensePlate}",
                    "OK");

               
                var original = Trips.FirstOrDefault(t => t.TripId == updatedTrip.TripId);
                if (original is not null)
                {
                    var newTripSection = _tripSectionBuilder.Build(updatedTrip);
                    var index = Trips.IndexOf(original);
                    Trips[index] = newTripSection;
                    SortTrips();
                }
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", sendResponse.Message ?? "Kon rit niet uitgeven.", "OK");
            }
        }


        /// <summary>
        /// Recalls a trip from a vehicle (if still possible).
        /// </summary>
        [RelayCommand]
        private async Task RecallTripAsync(TripSection trip)
        {
            var responseTrip = await _tripService.GetTripAsync(trip.TripId);

            if (!responseTrip.Success || responseTrip.Data is null)
            {
                await _dialogService.ShowAlertAsync("Fout", responseTrip.Message ?? "Kon rit niet ophalen.", "Ok");
                return;
            }

            var selectedTrip = responseTrip.Data;

            var response = await _tripService.RecallTripAsync(trip.TripId);

            if (response.Success && response.Data is not null)
            {
                var updatedTrip = response.Data;

                await _dialogService.ShowAlertAsync("Terughalen", $"Rit wordt teruggehaald uit {updatedTrip.Vehicle?.LicensePlate}", "OK");

                var original = Trips.FirstOrDefault(t => t.TripId == updatedTrip.TripId);
                if (original is not null)
                {
                    var newTripSection = _tripSectionBuilder.Build(updatedTrip);
                    var index = Trips.IndexOf(original);
                    Trips[index] = newTripSection;
                    SortTrips();
                }
            }
            else
            {
                await _dialogService.ShowAlertAsync("Fout", response.Message ?? "Kon rit niet uitgeven.", "OK");
            }


        }

        /// <summary>
        /// Prepares modal for creating new trip.
        /// </summary>
        public async Task PrepareFormAsync()
        {
            ResetForm();
            TripFormTitle = "Rit aanmaken";
            IsModalVisible = true;

            await LoadAvailableVehiclesAsync();
        }


        /// <summary>
        /// Loads all vehicles to populate selection dropdown.
        /// </summary>
        private async Task LoadAvailableVehiclesAsync()
        {
            try
            {
                if (UserId is null)
                {
                    await _dialogService.ShowAlertAsync("Fout", "Geen gebruiker gevonden. Log opnieuw in.", "Ok");
                    return;
                }

                var response = await _vehicleService.GetAllVehiclesAsync(UserId.Value);
                if (response.Success && response.Data is not null)
                {

                    await _mainThreadService.RunOnMainThreadAsync(() =>
                    {
                        AvailableVehicles.Clear();
                        foreach (var v in response.Data)
                        {
                            AvailableVehicles.Add(new VehicleSection
                            {
                                VehicleId = v.VehicleId,
                                LicensePlate = v.LicensePlate,
                                Description = v.Description,
                                DeviceName = v.DeviceName
                            });
                        }
                        return Task.CompletedTask;
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[FOUT] Voertuigen ophalen voor formulier: {ex.Message}");
            }
        }


        /// <summary>
        /// Sorts trips list by pickup datetime.
        /// </summary>
        private void SortTrips()
        {
            var sorted = Trips.OrderBy(t => t.PickupDateTime).ToList();

            Trips.Clear();
            foreach (var trip in sorted)
                Trips.Add(trip);
        }

        /// <summary>
        /// Clears form fields to default values.
        /// </summary>
        public void ResetForm()
        {
            TripDate = DateTime.Today;
            PickupTime = default;
            DropoffTime = default;

            PickupStreetAndNumber = string.Empty;
            PickupHousenumberAdd = string.Empty;
            PickupPostalcode = string.Empty;
            PickupCity = string.Empty;

            DropoffStreetAndNumber = string.Empty;
            DropoffHousenumberAdd = string.Empty;
            DropoffPostalcode = string.Empty;
            DropoffCity = string.Empty;

            SelectedPaymentType = default;
            SelectedVehicle = null;
            CustomerAmount = 0;

            PickupStreet = string.Empty;
            DropoffStreet = string.Empty;

            IsEditingTrip = false;


        }

        /// <summary>
        /// Changes form title and button visibility when editing toggles.
        /// </summary
        partial void OnIsEditingTripChanged(bool value)
        {
            TripFormTitle = value ? "Rit wijzigen" : "Rit aanmaken";
            OnPropertyChanged(nameof(IsSaveVisible));
            OnPropertyChanged(nameof(IsUpdateVisible));
        }
    }
}