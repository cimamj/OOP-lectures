using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes.Vehicles

{
    public abstract class Vehicle
    {
        public Guid Id { get; } //guid je unique identifier, veliki random string znakova 
        public string Manufacturer;
        public string Model;
        public Owner Owner { get; set; }
        public int YearOfManufacture { get; }

        public Vehicle(int yearOfManufacture)
        {
            Id = Guid.NewGuid();
            YearOfManufacture = yearOfManufacture;
        }

        public abstract bool ChangeOwner(Owner newOwner);

        public override string ToString()
        {
            return base.ToString() + $"Owner {Owner}\n" + $"Manufacturer {Manufacturer}\n" + $"Model {Model}\n";
        }

    }
}
