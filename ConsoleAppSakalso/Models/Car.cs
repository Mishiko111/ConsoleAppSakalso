namespace ConsoleAppSakalso.Models;

internal class Car : Vehicle
{

   public int Door { get; set; }

 public Car(string brand, string model, int realseYear,int door,decimal engine) 
        : base(brand, model, realseYear, engine)
    {
        Door = door;
    }
  

    public override void PrintVehicle()
    {
            base.PrintVehicle();
        Console.WriteLine($"karebis raodenoba: {Door}DR");
        
    }
}
