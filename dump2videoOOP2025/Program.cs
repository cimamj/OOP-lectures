//// See https://aka.ms/new-console-template for more information
using dump2videoOOP2025.Classes;
using dump2videoOOP2025.Classes.Vehicles.MotorPoweredVehicle; //nije dovoljno samo using classes iako su svi folderi koje koristim unutar toga 
using dump2videoOOP2025.Enums; //za importanje klase

////Console.WriteLine("Enter coordinates for square:");
////Square square = new Square();

////Console.Write("x1: "); square.x1 = int.Parse(Console.ReadLine());
////Console.Write("y1: "); square.y1 = int.Parse(Console.ReadLine());

////Console.Write("x2: "); square.x2 = int.Parse(Console.ReadLine());
////Console.Write("y2: "); square.y2 = int.Parse(Console.ReadLine());

////Console.Write("x3: "); square.x3 = int.Parse(Console.ReadLine());
////Console.Write("y3: "); square.y3 = int.Parse(Console.ReadLine());

////Console.Write("x4: "); square.x4 = int.Parse(Console.ReadLine());
////Console.Write("y4: "); square.y4 = int.Parse(Console.ReadLine());

////Console.WriteLine($"\nSquare side: {square.calculateSide()}");
////Console.WriteLine($"Square perimeter: {square.calculatePerimeter()}");
////Console.WriteLine($"Square surface: {square.calculateSurface()}");


//////TRIANGLE
////Console.WriteLine("Enter coordinates for right triangle");
////Console.Write("x1: "); int x1 = int.Parse(Console.ReadLine());
////Console.Write("y1: "); int y1 = int.Parse(Console.ReadLine());

////Console.Write("x2: "); int x2 = int.Parse(Console.ReadLine());
////Console.Write("y2: "); int y2 = int.Parse(Console.ReadLine());

////Console.Write("x3: "); int x3 = int.Parse(Console.ReadLine());
////Console.Write("y3: "); int y3 = int.Parse(Console.ReadLine());


////RightTriangle triangle = new RightTriangle()
////{
////    x1 = x1,
////    y1 = y1,
////    x2 = x2,
////    y2 = y2,
////    x3 = x3,
////    y3 = y3,
////};

////double[] sides = triangle.calculateSides();

////Console.WriteLine($"\nTriangle sides: {sides[0]}, {sides[1]}, {sides[2]}");
////Console.WriteLine($"Triangle perimeter: {triangle.calculatePerimeter()}");
////Console.WriteLine($"Triangle perimeter: {triangle.calculateSurface()}");



////Nastavak proslog zad
//var p1 = new Coordinate(0, 0);
//var p2 = new Coordinate(0, 5);
//var p3 = new Coordinate(5, 5);
//var p4 = new Coordinate(5, 0);

////var square = new Square(p1, p2, p3, p4);




//Console.WriteLine($"Square perimeter: {square.calculatePerimeter()}");
//Console.WriteLine($"Square surface: {square.calculateSurface()}");

//var t1 = new Coordinate(0, 0);
//var t2 = new Coordinate(5, 0);
//var t3 = new Coordinate(0, 5);
//t3.AddY(10);

//var triangle = new RightTriangle(t1, t2, t3);

//Console.WriteLine($"Triangle perimeter: {triangle.calculatePerimeter()}");
//Console.WriteLine($"Triangle perimeter: {triangle.calculateSurface()}");



var car = new Car(2000)
{
    Manufacturer = "Renault",
    Model = "Megane",
    Owner = new Owner()
    {
        FirstName = "Mate",
        LastName = "Matic",
        DateOfBirth = DateTime.Now.AddYears(-20),
        DrivingLicenseCategories = new List<DrivingLicenseCategory>() { DrivingLicenseCategory.A , DrivingLicenseCategory.A1, DrivingLicenseCategory.B},
        HasBoatLicense = true,
        IsMilitaryOfficer = true,
    },
    IslandLocation = "Vis"


};


var boat = new Boat(2004)
{
    Manufacturer = "Brod",
    Model = "Graso 19",
    Owner = new Owner()
    {
        FirstName = "Ivica",
        LastName = "Mamic",
        DateOfBirth = DateTime.Now.AddYears(-20),
        DrivingLicenseCategories = new List<DrivingLicenseCategory>() { DrivingLicenseCategory.A, DrivingLicenseCategory.A1, DrivingLicenseCategory.B },
        HasBoatLicense = true,
        IsMilitaryOfficer = false,
    },
      IslandLocation = "Vis"


};



var amphibia = new Amphibia(2009)
{
    Manufacturer = "Amphibia",
    Model = "Vojna",
    Owner = new Owner()
    {
        FirstName = "Mile",
        LastName = "Vukicevic",
        DateOfBirth = DateTime.Now.AddYears(-20),
        DrivingLicenseCategories = new List<DrivingLicenseCategory>() { DrivingLicenseCategory.A, DrivingLicenseCategory.A1, DrivingLicenseCategory.B },
        HasBoatLicense = true,
        IsMilitaryOfficer = true,
    },
    IslandLocation = "Vis"

};

var MilitaryOfficer = new Owner()
{
    FirstName = "Jure",
    LastName = "Mamic",
    DateOfBirth = DateTime.Now.AddYears(-20),
    DrivingLicenseCategories = new List<DrivingLicenseCategory>() { DrivingLicenseCategory.A, DrivingLicenseCategory.A1, DrivingLicenseCategory.B },
    HasBoatLicense = true,
    IsMilitaryOfficer = true,
};

var didCarChangeSucceed = car.ChangeOwner(MilitaryOfficer);
//insurance i registration enddate ce bit defaultna vrijednost 1.1. 2000neke
Console.WriteLine($""" 
ID: {car.Id}
Manufacturer: {car.Manufacturer}
Model: {car.Model}
Year of Manufacture: {car.YearOfManufacture}
Owner: {car.Owner.FirstName} {car.Owner.LastName}
Is registered: {car.CheckIsRegistered()}
Is insured: {car.CheckIsInsured()}
Did car change suceed {didCarChangeSucceed}\n\n
""");
Console.WriteLine($"Did insure {car.Insure(5)}\n\n");

car.MoveOnLand("Split");
boat.MoveOnWater("Brac", "Supetar");
amphibia.MoveOnWater("Vis", "Komiza");
Console.WriteLine("Novi ispis\n\n");
Console.WriteLine(car);
Console.WriteLine(boat);
Console.WriteLine(amphibia);

VehicleStore.Add(car);
VehicleStore.Add(amphibia);
VehicleStore.Add(boat);
VehicleStore.MoveAllLandVehiclesToCity("Split");
VehicleStore.PrintVehicles();