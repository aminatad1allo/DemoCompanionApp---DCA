using Xunit;
using Moq;
using FluentAssertions;
using DemoCompanion.App.ViewModel.User;
using DemoCompanion.App.Services.User;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;
using System.Threading.Tasks;

namespace DemoCompanion.Test
{
    public class UserViewModelTests
    {
        private UserViewModel CreateVm(
            IUserService? userService = null,
            IDialogService? dialogService = null)
        {
            return new UserViewModel(
                userService ?? Mock.Of<IUserService>(),
                dialogService ?? Mock.Of<IDialogService>());
        }

        [Fact]
        public async Task ChangePasswordAsync_ShouldShowSuccessAlert_AndResetForm()
        {
            var userMock = new Mock<IUserService>();
            userMock.Setup(s => s.UpdatePasswordAsync(It.IsAny<ChangePasswordDto>()))
                .ReturnsAsync(new ResponseDto<string>
                {
                    Success = true,
                    Message = "Wachtwoord gewijzigd",
                    Data = "OK"
                });

            var dialogMock = new Mock<IDialogService>();

            var vm = CreateVm(userMock.Object, dialogMock.Object);
            vm.CurrentPassword = "old";
            vm.NewPassword = "new";

            await vm.ChangePasswordAsync();

            dialogMock.Verify(d => d.ShowAlertAsync("Geslaagd", "Wachtwoord gewijzigd", "Ok"), Times.Once);

            vm.CurrentPassword.Should().BeEmpty();
            vm.NewPassword.Should().BeEmpty();
            vm.IsBusy.Should().BeFalse();
        }

        [Fact]
        public async Task ChangePasswordAsync_ShouldShowFailureAlert_WhenNotSuccess()
        {
            var userMock = new Mock<IUserService>();
            userMock.Setup(s => s.UpdatePasswordAsync(It.IsAny<ChangePasswordDto>()))
                .ReturnsAsync(new ResponseDto<string>
                {
                    Success = false,
                    Message = "Foutmelding"
                });

            var dialogMock = new Mock<IDialogService>();

            var vm = CreateVm(userMock.Object, dialogMock.Object);

            await vm.ChangePasswordAsync();

            dialogMock.Verify(d => d.ShowAlertAsync("Fout", "Foutmelding", "Ok"), Times.Once);
            vm.IsBusy.Should().BeFalse();
        }


        [Fact]
        public void ToggleCurrentPasswordVisibility_ShouldToggleIsCurrentPassword()
        {
            var vm = CreateVm();
            var original = vm.IsCurrentPassword;

            vm.ToggleCurrentPasswordVisibilityCommand.Execute(null);

            vm.IsCurrentPassword.Should().Be(!original);
        }

        [Fact]
        public void ToggleNewPasswordVisibility_ShouldToggleIsNewPassword()
        {
            var vm = CreateVm();
            var original = vm.IsNewPassword;

            vm.ToggleNewPasswordVisibilityCommand.Execute(null);

            vm.IsNewPassword.Should().Be(!original);
        }

        [Fact]
        public void ResetForm_ShouldClearFieldsAndResetToggles()
        {
            var vm = CreateVm();
            vm.CurrentPassword = "pass";
            vm.NewPassword = "new";
            vm.IsBusy = true;
            vm.IsCurrentPassword = false;
            vm.IsNewPassword = false;

            vm.ResetForm();

            vm.CurrentPassword.Should().BeEmpty();
            vm.NewPassword.Should().BeEmpty();
            vm.IsBusy.Should().BeFalse();
            vm.IsCurrentPassword.Should().BeTrue();
            vm.IsNewPassword.Should().BeTrue();
        }
    }
}
