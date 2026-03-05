namespace CRUD_NavascaBas.MVVM.Views;
using CRUD_NavascaBas.MVVM.Service;

public partial class MAINVIEW : ContentPage
{
    VehicleService service = new VehicleService();

    public MAINVIEW()
    {
        InitializeComponent();
        LoadVehicles();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadVehicles();
    }

    async void LoadVehicles()
    {
        var vehicles = await service.GetVehicles();
        vehicleList.ItemsSource = vehicles;
    }

    async void OnAddVehicle(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new CREATEVIEW());
    }

    async void OnEditClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        int id = (int)button.CommandParameter;

        await Navigation.PushAsync(new UDPATEVIEW(id));
    }

    async void OnSoftDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        int id = (int)button.CommandParameter;

        await service.SoftDeleteVehicle(id);
        LoadVehicles();
    }

    async void OnHardDeleteClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        int id = (int)button.CommandParameter;

        await service.DeleteVehicle(id);
        LoadVehicles();
    }
}