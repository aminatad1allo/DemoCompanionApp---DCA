using DemoCompanion.App.ViewModel.Auth;
using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Common;
using DemoCompanion.Models.DTOs;
using FluentAssertions;
using Moq;

namespace DemoCompanion.Test
{
    public class AuthViewModelTests
    {
        private AuthViewModel CreateVm(
            IAuthService? authService = null,
            ISessionService? sessionService = null,
            IDialogService? dialogService = null,
            IMainThreadService? mainThreadService = null,
            INavigationService? navigationService = null)
        {
            return new AuthViewModel(
                authService ?? Mock.Of<IAuthService>(),
                sessionService ?? Mock.Of<ISessionService>(),
                dialogService ?? Mock.Of<IDialogService>(),
                mainThreadService ?? Mock.Of<IMainThreadService>(m =>
                    m.RunOnMainThreadAsync(It.IsAny<Func<Task>>()) == Task.CompletedTask),
                navigationService ?? Mock.Of<INavigationService>());
        }

        [Fact]
        public void ResetForm_ShouldClearAllFields()
        {
            var vm = CreateVm();
            vm.Email = "test@test.com";
            vm.Password = "password";
            vm.Name = "Tester";
            vm.UserRole = Models.Models.Role.admin;
            vm.IsBusy = true;

            vm.ResetForm();

            vm.Email.Should().BeEmpty();
            vm.Password.Should().BeEmpty();
            vm.Name.Should().BeEmpty();
            vm.UserRole.Should().Be(0);
            vm.IsBusy.Should().BeFalse();
        }

        [Fact]
        public void TogglePasswordVisibility_ShouldInvertIsPassword()
        {
            var vm = CreateVm();
            var initial = vm.IsPassword;

            vm.TogglePasswordVisibilityCommand.Execute(null);

            vm.IsPassword.Should().Be(!initial);
        }

        [Fact]
        public async Task LoginAsync_ShouldShowAlert_WhenLoginFails()
        {
            var authMock = new Mock<IAuthService>();
            authMock.Setup(a => a.LoginAsync(It.IsAny<LoginDto>()))
                .ReturnsAsync(new ResponseDto<TokenDto> { Success = false, Message = "Invalid" });

            var dialogMock = new Mock<IDialogService>();

            var vm = CreateVm(authService: authMock.Object, dialogService: dialogMock.Object);

            vm.Email = "fail@test.com";
            vm.Password = "wrong";

            await vm.LoginAsync();

            dialogMock.Verify(d => d.ShowAlertAsync("Fout", "Ongeldige inloggegevens.", "Ok"), Times.Once);
            vm.IsBusy.Should().BeFalse();
        }

        [Fact]
        public async Task LoginAsync_ShouldCallNavigate_WhenRoleIsSales()
        {
            var authMock = new Mock<IAuthService>();
            authMock.Setup(a => a.LoginAsync(It.IsAny<LoginDto>()))
                .ReturnsAsync(new ResponseDto<TokenDto>
                {
                    Success = true,
                    Data = new TokenDto()
                });

            var sessionMock = new Mock<ISessionService>();
            sessionMock.SetupGet(s => s.UserRole).Returns("sales");

            var navMock = new Mock<INavigationService>();
            var mainThreadMock = new Mock<IMainThreadService>();
            mainThreadMock.Setup(m => m.RunOnMainThreadAsync(It.IsAny<Func<Task>>()))
                .Returns<Func<Task>>(f => f()); // <== voert lambda uit

            var vm = CreateVm(
                authService: authMock.Object,
                sessionService: sessionMock.Object,
                navigationService: navMock.Object,
                mainThreadService: mainThreadMock.Object);

            vm.Email = "sales@test.com";
            vm.Password = "password";

            await vm.LoginAsync();

            navMock.Verify(n => n.NavigateToTripOverviewPageAsync(), Times.Once);
        }


        [Fact]
        public async Task RegistrationAsync_ShouldShowSuccess_WhenOk()
        {
            var authMock = new Mock<IAuthService>();
            authMock.Setup(a => a.RegisterAsync(It.IsAny<RegistrationDto>()))
              .ReturnsAsync(new ResponseDto<UserDetailsDto>
              {
                  Success = true,
                  Message = "Registered",
                  Data = new UserDetailsDto() 
              });

            var dialogMock = new Mock<IDialogService>();


            var vm = CreateVm(authService: authMock.Object, dialogService: dialogMock.Object);

            vm.Email = "reg@test.com";
            vm.Name = "Name";
            vm.UserRole = Models.Models.Role.admin;

            await vm.RegistrationAsync();

            dialogMock.Verify(d => d.ShowAlertAsync("Geslaagd", "Registered", "Ok"), Times.Once);
        }

        [Fact]
        public async Task LogoutAsync_ShouldClearSession_AndNavigate()
        {
            var sessionMock = new Mock<ISessionService>();
            var navMock = new Mock<INavigationService>();
            var mainThreadMock = new Mock<IMainThreadService>();

            mainThreadMock.Setup(m => m.RunOnMainThreadAsync(It.IsAny<Func<Task>>()))
                .Returns<Func<Task>>(func => func());

            var vm = CreateVm(
                sessionService: sessionMock.Object,
                navigationService: navMock.Object,
                mainThreadService: mainThreadMock.Object);

            await vm.LogoutAsync();

            sessionMock.Verify(s => s.ClearSession(), Times.Once);
            navMock.Verify(n => n.NavigateToLoginPageAsync(), Times.Once);

        }
    }
}
