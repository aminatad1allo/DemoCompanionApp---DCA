
using DemoCompanion.App.ViewModel.Trip;
using DemoCompanion.Models.DTOs;

namespace DemoCompanion.App.Services.Trip
{
    /// <summary>
    /// Builds a TripDto from the TripsViewModel data for API submission.
    /// </summary>
    public class TripBuilderService : ITripBuilderService
    {
        /// <summary>
        /// Creates a TripDto based on the current form state in the TripsViewModel.
        /// Formats strings and ensures consistency (e.g., capitalization, uppercased postal codes).
        /// </summary>
        public TripDto BuildTrip(TripsViewModel tripsViewModel)
        {
            return new TripDto
            {
                UserId = tripsViewModel.UserId ?? 0,
                VehicleId = tripsViewModel.VehicleId,
                PickupDateTime = tripsViewModel.PickupDateTime,
                PickupStreet = CapitalizeFirst(tripsViewModel.PickupStreet),
                PickupHousenumber = tripsViewModel.PickupHousenumber,
                PickupHousenumberAdd = tripsViewModel.PickupHousenumberAdd,
                PickupPostalcode = tripsViewModel.PickupPostalcode?.ToUpper(),
                PickupCity = CapitalizeFirst(tripsViewModel.PickupCity),
                DropoffDateTime = tripsViewModel.DropoffDateTime,
                DropoffStreet = CapitalizeFirst(tripsViewModel.DropoffStreet),
                DropoffHousenumber = tripsViewModel.DropoffHousenumber,
                DropoffHousenumberAdd = tripsViewModel.DropoffHousenumberAdd,
                DropoffPostalcode = tripsViewModel.DropoffPostalcode?.ToUpper(),
                DropoffCity = CapitalizeFirst(tripsViewModel.DropoffCity),
                PaymentType = tripsViewModel.SelectedPaymentType,
                CustomerAmount = tripsViewModel.CustomerAmount
            };
        }

        /// <summary>
        /// Helper to capitalize the first letter of a string, rest lowercased.
        /// </summary>
        private static string? CapitalizeFirst(string? input)
        {
            if (string.IsNullOrWhiteSpace(input)) return input;
            input = input.Trim();
            return char.ToUpper(input[0]) + input.Substring(1).ToLower();
        }
    }
}
