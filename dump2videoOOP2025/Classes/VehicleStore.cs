using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dump2videoOOP2025.Classes.Vehicles;
using dump2videoOOP2025.Intefaces;


namespace dump2videoOOP2025.Classes
{
    public class VehicleStore
    {
        public static List<Vehicle> Vehicles = new List<Vehicle>(); //zasto ova linija ne radi?? ni njemu nije radila problem s namespaceovima valjda


        //polimorfizam keyword AS
        public static void MoveAllLandVehiclesToCity(string newCity)
        {
            foreach (var vehicle in Vehicles)
            {
                IMoveableOnLand landVehicle = vehicle as IMoveableOnLand;
                if (landVehicle != null)
                {
                    landVehicle.MoveOnLand(newCity);
                }
            }
        }
        public static bool PrintVehicles()
        {
            if (Vehicles.Count == 0) return false;
            foreach (var vehicle in Vehicles)
                {
                    Console.WriteLine(vehicle.ToString() + "\n");
                }
            return true;
        }

        public static bool Add(Vehicle NewVehicle)
        {
            Vehicles.Add(NewVehicle);
            return true;
        }

        public static bool Remove(Guid vehicleId)
        {
            foreach (var vehicle in Vehicles)
            {
                if (vehicleId == vehicle.Id)
                {
                    Vehicles.Remove(vehicle);
                    return true;
                }
            }
            return false;
        }
    }
}
