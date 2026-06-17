namespace ConsoleAppSakalso.Models;

internal class Vehicle

{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int RealseYear { get; set; }
    public decimal Engine {  get; set; }



    public Vehicle(string brand, string model, int realseYear, decimal engine)
    {
        Brand = brand;
        Model = model;
        RealseYear = realseYear;
        Engine = engine;
    }

    public virtual void PrintVehicle()
    {
        Console.WriteLine($"brand: {Brand}");
        Console.WriteLine($"model: {Model }");
        Console.WriteLine($"gamoshvebis weli: {RealseYear}");
        Console.WriteLine($"Dzravis moculoba: {Engine}CC");

    }



}
