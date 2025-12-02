using DemoCompanion.App.ViewModel.Trip;
using DemoCompanion.App.Services.Trip;
using DemoCompanion.App.Services.Vehicle;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.Models;
using Moq;
using DemoCompanionApp.Services.Trip;
using DemoCompanion.App.Services.Auth;
using FluentAssertions;
using DemoCompanion.Models.DTOs;
using System.Reflection;

namespace DemoCompanion.Test
{
    public class TripsViewModelTests
    {
        private TripsViewModel CreateViewModel(
            ITripService? tripService = null,
            ITripBuilderService? tripBuilder = null,
            ITripSectionBuilder? tripSectionBuilder = null,
            IVehicleService? vehicleService = null,
            ISessionService? sessionService = null,
            IDialogService? dialogService = null,
            IMainThreadService? mainThreadService = null,
            ILogService? logService = null)
        {
            return new TripsViewModel(
                tripService ?? Mock.Of<ITripService>(),
                tripBuilder ?? Mock.Of<ITripBuilderService>(),
                tripSectionBuilder ?? Mock.Of<ITripSectionBuilder>(),
                vehicleService ?? Mock.Of<IVehicleService>(),
                sessionService ?? Mock.Of<ISessionService>(s => s.UserId == 1),
                dialogService ?? Mock.Of<IDialogService>(),
                mainThreadService ?? Mock.Of<IMainThreadService>(m =>
                    m.RunOnMainThreadAsync(It.IsAny<Func<Task>>()) == Task.CompletedTask),
                logService ?? Mock.Of<ILogService>());
        }

        [Fact]
        public void ResetForm_ShouldClearAllRelevantFields()
        {
            var vm = CreateViewModel();
            vm.PickupStreetAndNumber = "Teststraat 123";
            vm.PickupPostalcode = "1234AB";
            vm.DropoffCity = "Gent";
            vm.CustomerAmount = 250;
            vm.SelectedVehicle = new VehicleSection { VehicleId = 42 };
            vm.IsEditingTrip = true;

            vm.ResetForm();

            vm.PickupStreetAndNumber.Should().BeEmpty();
            vm.PickupPostalcode.Should().BeEmpty();
            vm.DropoffCity.Should().BeEmpty();
            vm.CustomerAmount.Should().Be(0);
            vm.SelectedVehicle.Should().BeNull();
            vm.IsEditingTrip.Should().BeFalse();
        }

        [Fact]
        public async Task SaveTripAsync_ShouldShowValidationAlert_WhenFieldsMissing()
        {
            var dialogMock = new Mock<IDialogService>();
            var vm = CreateViewModel(dialogService: dialogMock.Object);

            vm.PickupStreetAndNumber = "";
            vm.PickupPostalcode = "1234AB";
            vm.PickupCity = "Teststad";
            vm.DropoffStreetAndNumber = "Ander straat 22";
            vm.DropoffPostalcode = "4321BA";
            vm.DropoffCity = "Andere stad";
            vm.SelectedVehicle = new VehicleSection { VehicleId = 1 };

            await vm.SaveTripAsync();

            dialogMock.Verify(x =>
                x.ShowAlertAsync("Rit onvolledig",
                "Alle velden zijn verplicht, behalve de huisnummertoevoeging.",
                "Ok"), Times.Once);
        }


        [Fact]
        public void TryValidatePostalCode_ShouldReturnFalse_AndShowAlert_WhenInvalidFormat()
        {
            var dialogMock = new Mock<IDialogService>();
            var vm = CreateViewModel(dialogService: dialogMock.Object);

            string? postal = "12AB";

            var method = vm.GetType()
                .GetMethod("TryValidatePostalCode", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;

            var result = (bool)method.Invoke(vm, new object[] { postal, "test" });

            result.Should().BeFalse();
            dialogMock.Verify(x => x.ShowAlertAsync(
                "Fout",
                "Ongeldige postcode voor het test. Gebruik een geldig formaat zoals '1234AB'",
                "Ok"), Times.Once);
        }

        [Fact]
        public void SortTrips_ShouldOrderByPickupDateTime()
        {
            var vm = CreateViewModel();

            vm.Trips.Add(new TripSection { TripId = 2, PickupDateTime = DateTime.Today.AddHours(14) });
            vm.Trips.Add(new TripSection { TripId = 1, PickupDateTime = DateTime.Today.AddHours(8) });
            vm.Trips.Add(new TripSection { TripId = 3, PickupDateTime = DateTime.Today.AddHours(18) });

            var tripsBeforeSort = vm.Trips.Select(t => t.TripId).ToList();

            vm.GetType()
                .GetMethod("SortTrips", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
                .Invoke(vm, new object[] { });

            var tripsAfterSort = vm.Trips.Select(t => t.TripId).ToList();

            tripsBeforeSort.Should().NotEqual(tripsAfterSort);
            tripsAfterSort.Should().Equal(1, 2, 3);
        }

        [Fact]
        public async Task PrepareFormAsync_ShouldResetForm_AndSetModalVisible()
        {
            var vm = CreateViewModel();
            vm.PickupStreetAndNumber = "Teststraat";
            vm.PickupPostalcode = "1234AB";

            await vm.PrepareFormAsync();

            vm.PickupStreetAndNumber.Should().BeEmpty();
            vm.PickupPostalcode.Should().BeEmpty();
            vm.IsModalVisible.Should().BeTrue();
        }

        public async Task FetchTripsAsync_ShouldLogError_OnException()
        {
            var logMock = new Mock<ILogService>();
            var tripServiceMock = new Mock<ITripService>();
            tripServiceMock.Setup(s => s.GetAllTrips(It.IsAny<int>())).ThrowsAsync(new Exception("Boom"));

            var vm = CreateViewModel(tripService: tripServiceMock.Object, logService: logMock.Object);

            await (Task)vm.GetType().GetMethod("FetchTripsAsync", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(vm, null);

            logMock.Verify(l => l.Log(It.Is<string>(s => s.Contains("Boom"))), Times.Once);
        }
    }
}