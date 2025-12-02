using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;

namespace DemoCompanion.App.Services.Trip
{
    /// <summary>
    /// Builds a TripSection model from TripDetailsDto for UI display.
    /// </summary>
    public class TripSectionBuilder : ITripSectionBuilder
    {
        /// <summary>
        /// Maps a TripDetailsDto received from the backend into a TripSection used by the UI.
        /// </summary>
        /// <param name="tripDetailsDto">The detailed trip data to convert.</param>
        /// <returns>A TripSection ready for display in lists or overviews.</returns>
        public TripSection Build(TripDetailsDto tripDetailsDto)
        {
            return new TripSection
            {
                TripId = tripDetailsDto.TripId,
                PickupDateTime = tripDetailsDto.PickupDateTime,
                PickupStreet = tripDetailsDto.PickupStreet,
                PickupHousenumber = tripDetailsDto.PickupHousenumber,
                PickupHousenumberAdd = tripDetailsDto.PickupHousenumberAdd,
                PickupPostalcode = tripDetailsDto.PickupPostalcode,
                PickupCity = tripDetailsDto.PickupCity,
                DropoffDateTime = tripDetailsDto.DropoffDateTime,
                DropoffStreet = tripDetailsDto.DropoffStreet,
                DropoffHousenumber = tripDetailsDto.DropoffHousenumber,
                DropoffHousenumberAdd = tripDetailsDto.DropoffHousenumberAdd,
                DropoffPostalcode = tripDetailsDto.DropoffPostalcode,
                DropoffCity = tripDetailsDto.DropoffCity,
                TripStatus = tripDetailsDto.TripStatus,
                LicensePlate = tripDetailsDto?.Vehicle?.LicensePlate
             
    };
        }
    }

}
