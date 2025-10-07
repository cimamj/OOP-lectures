using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicle.MotorPoweredVehicle
{
    public class Amphibia : MotorPoweredVehicle
    {
        public Amphibia(int yearOfManufacture) : base(yearOfManufacture) { }

        public override bool ChangeOwner(Owner newOwner)
        {
            if (!newOwner.CheckForRequiredDrivingLicenseCategory(Enums.DrivingLicenseCategory.B) || !newOwner.HasBoatLicense || !newOwner.IsMilitaryOfficer)
                return false;

            return base.ChangeOwner(newOwner);
        }
    }
}
