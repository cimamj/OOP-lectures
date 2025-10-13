using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicles.HumanPoweredVehicle
{
    public abstract class HumanPoweredVehicle : Vehicle
    {
        public HumanPoweredVehicle(int yearOfManufacture) : base(yearOfManufacture) { }

        public override bool ChangeOwner(Owner newOwner)
        {
            Owner = newOwner;
            return true;
        }
    }
}
