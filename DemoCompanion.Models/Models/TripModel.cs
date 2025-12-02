namespace DemoCompanion.Models.Models
{
    public class TripModel
    {
        public int TripId { get; set; }
        public PaymentType PaymentType { get; set; }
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
        public decimal CustomerAmount { get; set; }
        public Status TripStatus { get; set; }
        public int VehicleId { get; set; }
        public int UserId { get; set; }
    }

    public enum PaymentType
    {
        Contant,
        Rekening,
        Creditcard
    }

    public enum Status
    {
        Gepland,
        Uitgegeven,
        Bevestigd,
        Geweigerd,
        Gestart,
        Gestopt,
    }

}
