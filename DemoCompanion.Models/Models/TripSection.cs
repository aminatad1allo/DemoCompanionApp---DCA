
using System.Drawing;

namespace DemoCompanion.Models.Models

{
    public class TripSection
    {
        public int TripId { get; set; }
        public DateTime PickupDateTime { get; set; }
        public string? PickupStreet { get; set; }
        public int PickupHousenumber { get; set; }
        public string? PickupHousenumberAdd { get; set; }
        public string? PickupPostalcode { get; set; }
        public string? PickupCity { get; set; }

        public DateTime DropoffDateTime { get; set; }
        public string? DropoffStreet { get; set; }
        public int DropoffHousenumber { get; set; }
        public string? DropoffHousenumberAdd { get; set; }
        public string? DropoffPostalcode { get; set; }
        public string? DropoffCity { get; set; }
     
        public Status TripStatus { get; set; }
        public bool CanDispatch =>
     TripStatus == Status.Gepland  || TripStatus == Status.Geweigerd;

        public bool CanRecall =>
     (TripStatus == Status.Bevestigd || TripStatus == Status.Uitgegeven || TripStatus == Status.Geweigerd)
     && !CanDispatch;

        public bool CanShowSwipe => CanDispatch || CanRecall;

        public string? LicensePlate { get; set; }
        public string PickupTime => PickupDateTime.ToString("dd-MM-yyyy ") + PickupDateTime.ToString("HH:mm");
        public string DropoffTime => DropoffDateTime.ToString("HH:mm");
        public string StatusText => TripStatus.ToString();
        public string PickupAddress => $"Van: {PickupStreet} {PickupHousenumber}{(string.IsNullOrWhiteSpace(PickupHousenumberAdd) ? "" : " " + PickupHousenumberAdd)}, {PickupPostalcode} {PickupCity}";
        public string DropOffAddress => $"Naar: {DropoffStreet} {DropoffHousenumber}{(string.IsNullOrWhiteSpace(DropoffHousenumberAdd) ? "" : " " + DropoffHousenumberAdd)}, {DropoffPostalcode} {DropoffCity}";

    }
}
