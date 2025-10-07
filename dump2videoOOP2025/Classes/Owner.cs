using dump2videoOOP2025.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    public class Owner
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        //lista kategorija
        public List<DrivingLicenseCategory> DrivingLicenseCategories { get; set; } //i dalje prazna lista

        public bool HasBoatLicense { get; set; }
        public bool IsMilitaryOfficer { get; set; }

        public bool CheckForRequiredDrivingLicenseCategory(DrivingLicenseCategory drivingLicenseCategory) 
        {
            foreach (var category in DrivingLicenseCategories)
            {
                if (category == drivingLicenseCategory)
                    return true;
            }
            
            return false;
        }

    }
} 
   