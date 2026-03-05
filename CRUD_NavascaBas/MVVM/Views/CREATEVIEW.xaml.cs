namespace CRUD_NavascaBas.MVVM.Views;
using CRUD_NavascaBas.MVVM.Service;
using CRUD_NavascaBas.MVVM.Models;


public partial class CREATEVIEW : ContentPage
{
    VehicleService service = new VehicleService();
    public CREATEVIEW()
	{
		InitializeComponent();
	}

    async void OnSaveClicked(object sender, EventArgs e)
    {
        Vehicle vehicle = new Vehicle
        {
            ModelName = modelNameEntry.Text,
            assignedDriver = driverEntry.Text,
            IsActive = true
        };

        await service.AddVehicle(vehicle);

        await Navigation.PopAsync();
    }
}