using dump2videoOOP2025.Intefaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicles.MotorPoweredVehicle
{
    public class Amphibia : MotorPoweredVehicle, IMoveableOnWater, IMoveableOnLand
    {
        public Amphibia(int yearOfManufacture) : base(yearOfManufacture) { }
        public string PortLocation { get; set; }
        public string CityLocation { get; set; }

        public override bool ChangeOwner(Owner newOwner)
        {
            if (!newOwner.CheckForRequiredDrivingLicenseCategory(Enums.DrivingLicenseCategory.B) || !newOwner.HasBoatLicense || !newOwner.IsMilitaryOfficer)
                return false;

            Owner = newOwner;
            return true;
        }

        public void MoveOnWater(string newIsland, string newPort)
        {
            IslandLocation = newIsland;
            PortLocation = newPort;
            CityLocation = null;

        }

        public void MoveOnLand(string newCity)
        {
            CityLocation = newCity;
            PortLocation = null;
        }

        public override string ToString()
        {
            return base.ToString() + $"City location: {CityLocation}\n" + $"Port location: {PortLocation}\n";

        }
    }
}
