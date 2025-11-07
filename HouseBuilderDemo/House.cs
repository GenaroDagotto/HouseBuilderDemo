namespace HouseBuilderDemo;

public class House
{
    public int Rooms { get; set; }
    public int Floors { get; set; }
    public bool HasGarage { get; set; }
    public bool HasPool { get; set; }
    public bool HasGarden { get; set; }
    public string Material { get; set; } = "Unknown";

    public void ShowDetails()
    {
        Console.WriteLine("🏠 House Details:");
        Console.WriteLine($"Rooms: {Rooms}");
        Console.WriteLine($"Floors: {Floors}");
        Console.WriteLine($"Garage: {(HasGarage ? "Yes" : "No")}");
        Console.WriteLine($"Pool: {(HasPool ? "Yes" : "No")}");
        Console.WriteLine($"Garden: {(HasGarden ? "Yes" : "No")}");
        Console.WriteLine($"Material: {Material}");
    }
}