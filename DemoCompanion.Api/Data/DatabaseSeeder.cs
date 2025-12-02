using DemoCompanion.Api.Entities;
using DemoCompanion.Models.Models;
using Microsoft.EntityFrameworkCore;
using Role = DemoCompanion.Models.Models.Role;

namespace DemoCompanion.Api.Data
{
    public static class DatabaseSeeder
    {
        public static void Seed(DemoCompanionDbContext context)
        {
            context.Database.EnsureDeleted();
            context.Database.Migrate();

            SeedDatabase(context);
        }

        internal static void SeedDatabase(DemoCompanionDbContext context)
        {
            SeedOrganisation(context);
            SeedUsers(context);
            SeedVehicles(context);
            SeedTrips(context);
            SeedIntergrationToken(context);
        }

        private static void SeedOrganisation(DemoCompanionDbContext context)
        {
            var organisation = new List<Organisation>
            {
                new() { Name = "Euphoria Mobility"}
            };

            context.Organisation.AddRange(organisation);
            context.SaveChanges();
        }

        private static void SeedIntergrationToken(DemoCompanionDbContext context)
        {
            var intergrationToken = new List<IntergrationToken>
            {
                new() { OrganisationId = 1, UserName = "adiallo"}
            };

            context.IntergrationToken.AddRange(intergrationToken);
            context.SaveChanges();
        }

        private static void SeedUsers(DemoCompanionDbContext context)
        {
            var users = new List<User>
            {
                new() { Email = "ami@admin.nl", Name = "AmiAdmin", PasswordHash = "$2a$11$5XmfmDh8hDxZreA.J.cymeGrDiJQncyQJL2n.FJvMPmo2mFR4zBZG", UserRole = Role.admin, OrganisationId = 1,},
                new() { Email = "ami@sales.nl", Name = "AmiSales", PasswordHash = "$2a$11$wCCMFyWEs9nnttFIfcdcMev9upOHemZltc8gZL77JOCYaGoEFv1.2", UserRole = Role.sales, OrganisationId = 1 },
                new() { Email = "ami@sales1.nl",Name = "AmiSales1",  PasswordHash = "$2a$11$TPVk5fwBNULPedRpXm4ZluhpvnJrsIfmoJZrpEkD.LJGCXBMjoWh6", UserRole = Role.sales, OrganisationId = 1 },
               
            };

            context.User.AddRange(users);
            context.SaveChanges();
        }

        private static void SeedVehicles(DemoCompanionDbContext context)
        {
            var vehicles = new List<Vehicle>
            {
                new() { DeviceName = "Ami10", LicensePlate = "TEST145", IsBlocked = false, UserId = 3,  Description = "Staat bij stand 1", IsOnline = true},
                new() { DeviceName = "Ami11", LicensePlate = "TEST146", IsBlocked = false, UserId = 3,  Description = "Staat bij stand 2", IsOnline = true },
                new() { DeviceName = "Ami12", LicensePlate = "TEST147", IsBlocked = false, UserId = 3,  Description = "Staat bij stand 3", IsOnline = true},
                new() { DeviceName = "Ami13", LicensePlate = "TEST148", IsBlocked = false, UserId = 2,  Description = "Staat bij stand 4", IsOnline = true},
                new() { DeviceName = "Ami14", LicensePlate = "TEST149", IsBlocked = false, UserId = 2,  Description = "Staat bij stand 5", IsOnline = true },
                new() { DeviceName = "Ami15", LicensePlate = "TEST150", IsBlocked = false, UserId = 2,  Description = "Staat bij stand 6", IsOnline = true},
                new() { DeviceName = "Ami16", LicensePlate = "TEST151", IsBlocked = false, UserId = 2,  Description = "Staat bij stand 7", IsOnline = true},
                new() { DeviceName = "Ami17", LicensePlate = "TEST152", IsBlocked = false, UserId = 2,  Description = "Staat bij stand 8", IsOnline = false },
                new() { DeviceName = "Ami18", LicensePlate = "TEST153", IsBlocked = false, UserId = 2,  Description = "Staat bij stand 9", IsOnline = false}
            };

            context.Vehicle.AddRange(vehicles);
            context.SaveChanges();
        }

        private static void SeedTrips(DemoCompanionDbContext context)
        {
            var trips = new List<Trip>
            {
                new() { PaymentType = PaymentType.Contant, PickupDateTime = DateTime.Now.AddHours(2), PickupStreet = "Hogeschoollaan", PickupHousenumber = 1,
                PickupPostalcode = "4818CR", PickupCity = "Breda", DropoffDateTime = DateTime.Now.AddHours(2.5), DropoffStreet = "Henri Verbuntstraat", DropoffHousenumber = 5,
                DropoffPostalcode = "5025WP",  DropoffCity = "Tilburg", CustomerAmount = 10.68m, VehicleId = 1, UserId = 3},

                new() { PaymentType = PaymentType.Rekening, PickupDateTime = DateTime.Now.AddHours(3), PickupStreet = "Westpoint", PickupHousenumber = 161,
                PickupPostalcode = "5038KG", PickupCity = "Tilburg", DropoffDateTime = DateTime.Now.AddHours(3.5), DropoffStreet = "Hilvarenbeekse weg", DropoffHousenumber = 60,
                DropoffPostalcode = "5022GC",  DropoffCity = "Tilburg", CustomerAmount = 7.85m, VehicleId = 2, UserId = 3, TripStatus = Status.Bevestigd},

                new() { PaymentType = PaymentType.Creditcard, PickupDateTime = DateTime.Now.AddHours(4), PickupStreet = "Warandelaan", PickupHousenumber = 2,
                PickupPostalcode = "5037AB", PickupCity = "Tilburg", DropoffDateTime = DateTime.Now.AddHours(4.5), DropoffStreet = "Wilhelminapark", DropoffHousenumber = 36,
                DropoffPostalcode = "5041EC",  DropoffCity = "Tilburg", CustomerAmount = 5.93m, VehicleId = 3, UserId = 3, TripStatus = Status.Gestart},

                 new() { PaymentType = PaymentType.Contant, PickupDateTime = DateTime.Now.AddHours(2), PickupStreet = "Hogeschoollaan", PickupHousenumber = 1,
                PickupPostalcode = "4818CR", PickupCity = "Breda", DropoffDateTime = DateTime.Now.AddHours(2.5), DropoffStreet = "Henri Verbuntstraat", DropoffHousenumber = 5,
                DropoffPostalcode = "5025WP",  DropoffCity = "Tilburg", CustomerAmount = 10.68m, VehicleId = 4, UserId = 2},

                new() { PaymentType = PaymentType.Rekening, PickupDateTime = DateTime.Now.AddHours(3), PickupStreet = "Westpoint", PickupHousenumber = 161,
                PickupPostalcode = "5038KG", PickupCity = "Tilburg", DropoffDateTime = DateTime.Now.AddHours(3.5), DropoffStreet = "Hilvarenbeekse weg", DropoffHousenumber = 60,
                DropoffPostalcode = "5022GC",  DropoffCity = "Tilburg", CustomerAmount = 7.85m, VehicleId = 8, UserId = 2, TripStatus = Status.Uitgegeven},

                new() { PaymentType = PaymentType.Creditcard, PickupDateTime = DateTime.Now.AddHours(4), PickupStreet = "Warandelaan", PickupHousenumber = 2,
                PickupPostalcode = "5037AB", PickupCity = "Tilburg", DropoffDateTime = DateTime.Now.AddHours(4.5), DropoffStreet = "Wilhelminapark", DropoffHousenumber = 36,
                DropoffPostalcode = "5041EC",  DropoffCity = "Tilburg", CustomerAmount = 5.93m, VehicleId = 7, UserId = 2, TripStatus = Status.Bevestigd},

                  new() { PaymentType = PaymentType.Contant, PickupDateTime = DateTime.Now.AddHours(2), PickupStreet = "Hogeschoollaan", PickupHousenumber = 1,
                PickupPostalcode = "4818CR", PickupCity = "Breda", DropoffDateTime = DateTime.Now.AddHours(2.5), DropoffStreet = "Henri Verbuntstraat", DropoffHousenumber = 5,
                DropoffPostalcode = "5025WP",  DropoffCity = "Tilburg", CustomerAmount = 10.68m, VehicleId = 6, UserId = 2, TripStatus = Status.Geweigerd},

                new() { PaymentType = PaymentType.Rekening, PickupDateTime = DateTime.Now.AddHours(3), PickupStreet = "Westpoint", PickupHousenumber = 161,
                PickupPostalcode = "5038KG", PickupCity = "Tilburg", DropoffDateTime = DateTime.Now.AddHours(3.5), DropoffStreet = "Hilvarenbeekse weg", DropoffHousenumber = 60,
                DropoffPostalcode = "5022GC",  DropoffCity = "Tilburg", CustomerAmount = 7.85m, VehicleId = 5, UserId = 2, TripStatus = Status.Gestart},

                new() { PaymentType = PaymentType.Creditcard, PickupDateTime = DateTime.Now.AddHours(4), PickupStreet = "Warandelaan", PickupHousenumber = 2,
                PickupPostalcode = "5037AB", PickupCity = "Tilburg", DropoffDateTime = DateTime.Now.AddHours(4.5), DropoffStreet = "Wilhelminapark", DropoffHousenumber = 36,
                DropoffPostalcode = "5041EC",  DropoffCity = "Tilburg", CustomerAmount = 5.93m, VehicleId = 4, UserId = 2, TripStatus = Status.Gestopt}
            };

            context.Trip.AddRange(trips);
            context.SaveChanges();
        }
    }
}