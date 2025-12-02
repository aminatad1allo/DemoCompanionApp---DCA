using DemoCompanion.App.ViewModel.Trip;

namespace DemoCompanionApp
{
    /// <summary>
    /// Represents the trip overview page that displays and manages trips.
    /// </summary>
    public partial class TripOverviewPage : ContentPage
    {
        public TripOverviewPage(TripsViewModel tripsViewModel)
        {
            InitializeComponent();
            BindingContext = tripsViewModel;

            // Hide modal when a trip has been saved
            tripsViewModel.TripSaved += () =>
            {
                tripsViewModel.IsModalVisible = false;
                
            };
        }

        /// <summary>
        /// Opens the modal to create a new trip.
        /// </summary>
        private async void OnAddTripClicked(object sender, EventArgs e)
        {
            var vm = (TripsViewModel)BindingContext;
            vm.ResetForm(); 
            vm.TripFormTitle = "Rit aanmaken";
            vm.IsModalVisible = true;
            await vm.PrepareFormAsync();
        }

        /// <summary>
        /// Cancels the modal form for creating or editing a trip.
        /// </summary>
        private void OnCancelClicked(object sender, EventArgs e)
        {
            var vm = (TripsViewModel)BindingContext;
            vm.IsModalVisible = false;
        }
    }
}