using dump2videoOOP2025.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dump2videoOOP2025.Classes
{
    internal class Owner
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        //lista kategorija
        public List<DrivingLicenseCategory> DrivingLicenseCategories { get; set; } //i dalje prazna lista
      }
} 
   