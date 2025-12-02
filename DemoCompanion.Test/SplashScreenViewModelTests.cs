using DemoCompanion.App.Services.Auth;
using DemoCompanion.App.Services.Common;
using DemoCompanion.App.ViewModel.SplashScreen;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

public class SplashScreenViewModelTests
{
    private SplashScreenViewModel CreateVm(
        ISessionService? session = null,
        IMainThreadService? mainThread = null,
        INavigationService? navigation = null,
        IAppPreferencesService? prefs = null)
    {
        return new SplashScreenViewModel(
            session ?? Mock.Of<ISessionService>(),
            mainThread ?? Mock.Of<IMainThreadService>(m =>
                m.RunOnMainThreadAsync(It.IsAny<Func<Task>>()) == Task.CompletedTask),
            navigation ?? Mock.Of<INavigationService>(),
            prefs ?? Mock.Of<IAppPreferencesService>());
    }

    private Mock<IMainThreadService> CreateImmediateMainThreadMock()
    {
        var mainThreadMock = new Mock<IMainThreadService>();
        mainThreadMock.Setup(m => m.RunOnMainThreadAsync(It.IsAny<Func<Task>>()))
            .Returns<Func<Task>>(func => func());
        return mainThreadMock;
    }

    [Fact]
    public async Task InitializeAsync_ShouldNavigateToOnboarding_WhenFirstTime()
    {
        var prefsMock = new Mock<IAppPreferencesService>();
        prefsMock.SetupGet(p => p.HasOpenedApp).Returns(false);

        var navMock = new Mock<INavigationService>();
        var mainThreadMock = CreateImmediateMainThreadMock();

        var vm = CreateVm(
            prefs: prefsMock.Object,
            navigation: navMock.Object,
            mainThread: mainThreadMock.Object);

        await vm.InitializeAsync();

        navMock.Verify(n => n.NavigateToOnboardingPageAsync(), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_ShouldNavigateToLogin_WhenNoUserId()
    {
        var prefsMock = new Mock<IAppPreferencesService>();
        prefsMock.SetupGet(p => p.HasOpenedApp).Returns(true);

        var sessionMock = new Mock<ISessionService>();
        sessionMock.SetupGet(s => s.UserId).Returns((int?)null);

        var navMock = new Mock<INavigationService>();
        var mainThreadMock = CreateImmediateMainThreadMock();

        var vm = CreateVm(
            session: sessionMock.Object,
            prefs: prefsMock.Object,
            navigation: navMock.Object,
            mainThread: mainThreadMock.Object);

        await vm.InitializeAsync();

        navMock.Verify(n => n.NavigateToLoginPageAsync(), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_ShouldNavigateToRegister_WhenAdmin()
    {
        var prefsMock = new Mock<IAppPreferencesService>();
        prefsMock.SetupGet(p => p.HasOpenedApp).Returns(true);

        var sessionMock = new Mock<ISessionService>();
        sessionMock.SetupGet(s => s.UserId).Returns(1);
        sessionMock.SetupGet(s => s.UserRole).Returns("admin");

        var navMock = new Mock<INavigationService>();
        var mainThreadMock = CreateImmediateMainThreadMock();

        var vm = CreateVm(
            session: sessionMock.Object,
            prefs: prefsMock.Object,
            navigation: navMock.Object,
            mainThread: mainThreadMock.Object);

        await vm.InitializeAsync();

        navMock.Verify(n => n.NavigateToRegisterPageAsync(), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_ShouldNavigateToTripOverview_WhenSales()
    {
        var prefsMock = new Mock<IAppPreferencesService>();
        prefsMock.SetupGet(p => p.HasOpenedApp).Returns(true);

        var sessionMock = new Mock<ISessionService>();
        sessionMock.SetupGet(s => s.UserId).Returns(1);
        sessionMock.SetupGet(s => s.UserRole).Returns("sales");

        var navMock = new Mock<INavigationService>();
        var mainThreadMock = CreateImmediateMainThreadMock();

        var vm = CreateVm(
            session: sessionMock.Object,
            prefs: prefsMock.Object,
            navigation: navMock.Object,
            mainThread: mainThreadMock.Object);

        await vm.InitializeAsync();

        navMock.Verify(n => n.NavigateToTripOverviewPageAsync(), Times.Once);
    }

    [Fact]
    public async Task InitializeAsync_ShouldRunOnlyOnce()
    {
        var prefsMock = new Mock<IAppPreferencesService>();
        prefsMock.SetupGet(p => p.HasOpenedApp).Returns(false);

        var navMock = new Mock<INavigationService>();
        var mainThreadMock = CreateImmediateMainThreadMock();

        var vm = CreateVm(
            prefs: prefsMock.Object,
            navigation: navMock.Object,
            mainThread: mainThreadMock.Object);

        await vm.InitializeAsync();
        await vm.InitializeAsync(); // tweede keer mag niets doen

        navMock.Verify(n => n.NavigateToOnboardingPageAsync(), Times.Once);
    }
}
