using CRUD_NavascaBas.MVVM.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace CRUD_NavascaBas.MVVM.Service
{
    public  class VehicleService
    {
        string baseUrl = "https://69a957d432e2d46caf45fd28.mockapi.io/api/vehicles/Vehicles";
        HttpClient client = new HttpClient();

        public async Task<List<Vehicle>> GetVehicles()
        {
            var response = await client.GetStringAsync(baseUrl);
            return JsonSerializer.Deserialize<List<Vehicle>>(response);
        }

        public async Task AddVehicle(Vehicle vehicle)
        {
            var json = JsonSerializer.Serialize(vehicle);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PostAsync(baseUrl, content);
        }

        public async Task UpdateVehicle(int id, Vehicle vehicle)
        {
            var json = JsonSerializer.Serialize(vehicle);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PutAsync($"{baseUrl}/{id}", content);
        }

        public async Task DeleteVehicle(int id)
        {
            await client.DeleteAsync($"{baseUrl}/{id}");
        }

        public async Task SoftDeleteVehicle(int id)
        {
            var vehicle = new Vehicle { IsActive = false };

            var json = JsonSerializer.Serialize(vehicle);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            await client.PutAsync($"{baseUrl}/softdelete/{id}", content);
        }
    }
}
