using DemoCompanion.App.ViewModel.Vehicle;
using DemoCompanion.Models.Models;

namespace DemoCompanionApp;

public partial class VehiclePage : ContentPage
{
    /// <summary>
    /// Represents the vehicle page that displays and manages vehicles.
    /// </summary>
    public VehiclePage(VehicleViewModel vehicleViewModel)
    {
        InitializeComponent();
        BindingContext = vehicleViewModel;

        // Close modal when a vehicle has been saved
        vehicleViewModel.VehicleSaved += () =>
        {
            vehicleViewModel.IsModalVisible = false;

        };
    }

    /// <summary>
    /// Opens the modal form to create a new vehicle.
    /// </summary>
    private void OnAddVehicleClicked(object sender, EventArgs e)
    {
        var vm = (VehicleViewModel)BindingContext;
        vm.ResetForm();
        vm.VehicleFormTitle = "Wagen aanmaken";
        vm.IsModalVisible = true;
    }

    /// <summary>
    /// Cancels the modal form for creating or editing a vehicle.
    /// </summary>
    private void OnCancelClicked(object sender, EventArgs e)
    {
        var vm = (VehicleViewModel)BindingContext;
        vm.IsModalVisible = false;
    }

    /// <summary>
    /// Handles selection of a vehicle from the list, opening it for editing.
    /// </summary>
    private async void OnVehicleSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is VehicleSection selectedVehicle)
        {
            var viewModel = (VehicleViewModel)BindingContext;
            await viewModel.SelectVehicleAsync(selectedVehicle);
            ((CollectionView)sender).SelectedItem = null;

        }
    }

    /// <summary>
    /// Loads all vehicles when the page appears.
    /// </summary>
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is VehicleViewModel vm)
        {
            await vm.LoadVehiclesAsync();
        }
    }

}