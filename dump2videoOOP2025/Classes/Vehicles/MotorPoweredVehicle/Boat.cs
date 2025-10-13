using dump2videoOOP2025.Intefaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicles.MotorPoweredVehicle
{
    public class Boat : MotorPoweredVehicle, IMoveableOnWater
    {
        public Boat(int yearOfManufacture) : base(yearOfManufacture) { }
        public string PortLocation { get; set; }

        public override bool ChangeOwner(Owner newOwner)
        {
            if (!newOwner.HasBoatLicense)
                return false;
            Owner = newOwner;
            return true;
        }

        public void MoveOnWater(string newIsland, string newPort)
        {
            IslandLocation = newIsland;
            PortLocation = newPort;
            
        }

        public override string ToString()
        {
            return base.ToString() + $"Port location: {PortLocation}";
        }
    }
}
