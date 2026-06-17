using ConsoleAppSakalso.Models;

Console.WriteLine("==== CAR ===");

Car car = new Car ("Mercedes","e500",1993,4,5000);


Bus bus = new Bus("Setra", "517", 2015, 38, 13000);

Plane plane = new Plane("Boeng", "B-29 Superfortress", 1942, 54900,"AirCraft",2);




car.PrintVehicle();
Console.WriteLine("\n");
Console.WriteLine("==== Bus ====");
bus.PrintVehicle();
Console.WriteLine("\n");
Console.WriteLine("==== Plane ====");
plane.PrintVehicle();
