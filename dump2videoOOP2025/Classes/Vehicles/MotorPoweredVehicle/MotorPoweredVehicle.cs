using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicles.MotorPoweredVehicle
{
    public abstract class MotorPoweredVehicle : Vehicle
    {
        public MotorPoweredVehicle(int yearOfManufacture) : base(yearOfManufacture) { }

        public string IslandLocation { get; set; } //svi se nalaze na otoku, auto moze i u gradu, a brod u luci
        public DateTime RegistrationEndDate { get; private set; }
        private DateTime _insuranceEndDate;

        //public override bool ChangeOwner(Owner newOwner)
        //{
        //    return base.ChangeOwner(newOwner);
        //}



        //metoda je li auto registrirano vraca true false 
        public bool CheckIsRegistered()
        {
            return RegistrationEndDate > DateTime.Now;
        }

        public bool CheckIsInsured()
        {
            return _insuranceEndDate > DateTime.Now;
        }

        public bool RegistrationHandle()
        {
            if (CheckIsRegistered()) return false;

            else
            {
                RegistrationEndDate = DateTime.Now.AddYears(1);
                return true;
            }

        }

        public bool Insure(int durationInMonths)
        {
            if (!CheckIsRegistered() || CheckIsInsured()) return false;

            else
            {
                _insuranceEndDate = DateTime.Now.AddMonths(durationInMonths);
                return true;
            }

        }

        
    }
}
