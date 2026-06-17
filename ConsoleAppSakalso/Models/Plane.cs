

namespace ConsoleAppSakalso.Models;

internal class Plane: Vehicle
{
 
    public string Type { get; set; }

    public int Pilots { get; set; }
   public Plane(string brand, string model, int realseYear, decimal engine,string type,int pilots) 
        : base(brand, model, realseYear, engine)
    {
        Type = type;
        Pilots = pilots;

    }

    public override void PrintVehicle()
    {
            base.PrintVehicle();
        Console.WriteLine($"Tvitfrinavis tipi: {Type}");
        Console.WriteLine($"Pilotis raodenoba: {Pilots}");

    }




}
