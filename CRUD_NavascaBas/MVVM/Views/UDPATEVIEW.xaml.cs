namespace CRUD_NavascaBas.MVVM.Views;
using CRUD_NavascaBas.MVVM.Service;
using CRUD_NavascaBas.MVVM.Models;


public partial class UDPATEVIEW : ContentPage
{
    VehicleService service = new VehicleService();
    int vehicleId;

    public UDPATEVIEW(int id)
	{
		InitializeComponent();
        vehicleId = id;
    }

    async void OnUpdateClicked(object sender, EventArgs e)
    {
        Vehicle vehicle = new Vehicle
        {
            Id = vehicleId,
            ModelName = modelNameEntry.Text,
            assignedDriver = driverEntry.Text,
            IsActive = true
        };

        await service.UpdateVehicle(vehicleId, vehicle);

        await Navigation.PopAsync();
    }
}