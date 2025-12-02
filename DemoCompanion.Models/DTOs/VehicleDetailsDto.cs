
namespace DemoCompanion.Models.DTOs
{
    public class VehicleDetailsDto
    {
        public int VehicleId { get; set; }
        public string? DeviceName { get; set; }
        public string? LicensePlate { get; set; }
        public bool? IsBlocked { get; set; }
        public bool? IsOnline { get; set; }
        public int UserId { get; set; }
        public string? Description { get; set; }
    }
}
