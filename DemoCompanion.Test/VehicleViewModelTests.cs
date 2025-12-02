using DemoCompanion.App.ViewModel.Vehicle;
using DemoCompanion.App.Services.Vehicle;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;
using DemoCompanion.Models.Models;
using Moq;
using FluentAssertions;
using DemoCompanion.App.Services.Auth;

namespace DemoCompanion.Test
{
    public class VehicleViewModelTests
    {
        private VehicleViewModel CreateVm(
            IVehicleService? vehicleService = null,
            IVehicleBuilderService? builder = null,
            IVehicleSectionBuilder? sectionBuilder = null,
            ISessionService? sessionService = null,
            IDialogService? dialog = null)
        {
            return new VehicleViewModel(
                vehicleService ?? Mock.Of<IVehicleService>(),
                builder ?? Mock.Of<IVehicleBuilderService>(),
                sectionBuilder ?? Mock.Of<IVehicleSectionBuilder>(),
                sessionService ?? Mock.Of<ISessionService>(s => s.UserId == 1),
                dialog ?? Mock.Of<IDialogService>()
            );
        }

        [Fact]
        public async Task SaveVehicleAsync_ShouldShowAlert_WhenFieldsMissing()
        {
            var dialogMock = new Mock<IDialogService>();
            var vm = CreateVm(dialog: dialogMock.Object);

            vm.LicensePlate = ""; // trigger lege validatie
            vm.DeviceName = null;

            await vm.SaveVehicleAsync();

            dialogMock.Verify(d => d.ShowAlertAsync(
                "Wagen onvolledig",
                "Alle velden zijn verplicht, behalve de opmerking.",
                "Ok"), Times.Once);
        }

        [Fact]
        public async Task SaveVehicleAsync_ShouldAddVehicle_WhenValid()
        {
            var vehicleDto = new VehicleDetailsDto { VehicleId = 1 };
            var section = new VehicleSection { VehicleId = 1 };

            var builderMock = new Mock<IVehicleBuilderService>();
            builderMock.Setup(b => b.BuildVehicle(It.IsAny<VehicleViewModel>()))
                .Returns(new VehicleDto());

            var sectionBuilderMock = new Mock<IVehicleSectionBuilder>();
            sectionBuilderMock.Setup(s => s.Build(vehicleDto)).Returns(section);

            var serviceMock = new Mock<IVehicleService>();
            serviceMock.Setup(s => s.SaveVehicleAsync(It.IsAny<int>(), It.IsAny<VehicleDto>()))
                .ReturnsAsync(new ResponseDto<VehicleDetailsDto> { Success = true, Data = vehicleDto });

            var vm = CreateVm(serviceMock.Object, builderMock.Object, sectionBuilderMock.Object);

            vm.LicensePlate = "abc";
            vm.DeviceName = "device";

            await vm.SaveVehicleAsync();

            vm.Vehicle.Should().Contain(section);
        }

        [Fact]
        public void ResetForm_ShouldClearFields()
        {
            var vm = CreateVm();
            vm.LicensePlate = "AA";
            vm.DeviceName = "BB";
            vm.Description = "CC";
            vm.IsEditingVehicle = true;

            vm.ResetForm();

            vm.LicensePlate.Should().BeEmpty();
            vm.DeviceName.Should().BeEmpty();
            vm.Description.Should().BeEmpty();
            vm.IsEditingVehicle.Should().BeFalse();
        }

        [Fact]
        public async Task SelectVehicleAsync_ShouldLoadData_AndSetEditing()
        {
            var serviceMock = new Mock<IVehicleService>();
            var dto = new VehicleDetailsDto
            {
                LicensePlate = "AB",
                DeviceName = "dev",
                Description = "desc"
            };
            serviceMock.Setup(s => s.GetVehicleAsync(It.IsAny<int>()))
                .ReturnsAsync(new ResponseDto<VehicleDetailsDto> { Success = true, Data = dto });

            var vm = CreateVm(vehicleService: serviceMock.Object);

            await vm.SelectVehicleAsync(new VehicleSection { VehicleId = 1 });

            vm.LicensePlate.Should().Be("AB");
            vm.DeviceName.Should().Be("dev");
            vm.Description.Should().Be("desc");
            vm.IsEditingVehicle.Should().BeTrue();
            vm.IsModalVisible.Should().BeTrue();
        }

        [Fact]
        public async Task LoadVehiclesAsync_ShouldFillList()
        {
            var serviceMock = new Mock<IVehicleService>();
            serviceMock.Setup(s => s.GetAllVehiclesAsync(It.IsAny<int>()))
                .ReturnsAsync(new ResponseDto<List<VehicleDetailsDto>>
                {
                    Success = true,
                    Data = new List<VehicleDetailsDto> { new VehicleDetailsDto { VehicleId = 1 } }
                });

            var sectionBuilderMock = new Mock<IVehicleSectionBuilder>();
            sectionBuilderMock.Setup(s => s.Build(It.IsAny<VehicleDetailsDto>()))
                .Returns(new VehicleSection { VehicleId = 1 });

            var vm = CreateVm(vehicleService: serviceMock.Object, sectionBuilder: sectionBuilderMock.Object);

            await vm.LoadVehiclesAsync();

            vm.Vehicle.Should().NotBeEmpty();
            vm.Vehicle.First().VehicleId.Should().Be(1);
        }
    }
}
