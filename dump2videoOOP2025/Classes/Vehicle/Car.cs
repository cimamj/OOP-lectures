using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    internal class Car
    {
        public Guid Id { get;  } //guid je unique identifier, veliki random string znakova 
        public string Manufacturer;
        public string Model;
        public int YearOfManufacture { get;  }
        public DateTime RegistrationEndDate { get; private set; }
        private DateTime _insuranceEndDate;
        public Owner Owner { get; set; }
        
       public Car(int yearOfManufacture)
    {
        Id = Guid.NewGuid();
            YearOfManufacture = yearOfManufacture;
    }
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

            else { 
            RegistrationEndDate = DateTime.Now.AddYears(1);
            return true;
            }
            
        }

        public bool Insure(int durationInMonths)
        {
            if(!CheckIsRegistered() || CheckIsInsured()) return false;

            else
            {
            _insuranceEndDate = DateTime.Now.AddMonths(durationInMonths);
            return true;
            }
           
        }
    }

  
}
