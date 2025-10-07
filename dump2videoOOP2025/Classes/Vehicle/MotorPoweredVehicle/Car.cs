using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicle.MotorPoweredVehicle
{
    public class Car : MotorPoweredVehicle
    {
        public Car(int yearOfManufacture) : base(yearOfManufacture) { }
        public override bool ChangeOwner(Owner newOwner)
        {
           
            //sad ode triba logika za ima li b dozvolu ali isto ces copy pastat u ostalim vozilima, bolje je napisat negdi i od tu vadit pozivat

            if (!newOwner.CheckForRequiredDrivingLicenseCategory(Enums.DrivingLicenseCategory.B))
                return false;

            //Owner = newOwner; 
            //return true; nes to pisat nego samo pozovi base
            return base.ChangeOwner(newOwner);
        }
    }
}
