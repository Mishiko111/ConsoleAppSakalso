
namespace ConsoleAppSakalso.Models;

internal class Bus:Vehicle
{
    public decimal Peoplecapacity { get; set; }

  public Bus(string brand, string model, int realseYear, decimal peoplecapacity,decimal engine)
        : base(brand, model, realseYear, engine)
    {
        Peoplecapacity = peoplecapacity;
    }

 
       public override void PrintVehicle()
    {
        base.PrintVehicle();
        Console.WriteLine($"xalxis raodenoba: {Peoplecapacity} kaciani ");
    }
}



