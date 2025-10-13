using dump2videoOOP2025.Intefaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicles.MotorPoweredVehicle
{
    public class Car : MotorPoweredVehicle, IMoveableOnLand
    {
        public Car(int yearOfManufacture) : base(yearOfManufacture) { }
        public string CityLocation { get; set; }
        public override bool ChangeOwner(Owner newOwner)
        {
           
            //sad ode triba logika za ima li b dozvolu ali isto ces copy pastat u ostalim vozilima, bolje je napisat negdi i od tu vadit pozivat

            if (!newOwner.CheckForRequiredDrivingLicenseCategory(Enums.DrivingLicenseCategory.B))
                return false;

            //Owner = newOwner; 
            //return true; nes to pisat nego samo pozovi base
            Owner = newOwner;
            return true;
        }

        //moras implementirati metodu interfacea i abstract metoda iz abstract klasa
        public void MoveOnLand(string newCity)
        {
            CityLocation = newCity;
        }

        public override string ToString()
        {
            return base.ToString() + $"City location: {CityLocation}";
        }
    }
}
