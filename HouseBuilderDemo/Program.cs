using HouseBuilderDemo;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== House Builder Demo ===");

        // Ejemplo 1: casa completa
        var house1 = new HouseBuilder()
            .SetRooms(4)
            .SetFloors(2)
            .AddGarage()
            .AddPool()
            .SetMaterial("Brick")
            .Build();

        house1.ShowDetails();

        Console.WriteLine("\n--- Another example ---\n");

        // Ejemplo 2: casa simple
        var house2 = new HouseBuilder()
            .SetRooms(2)
            .SetFloors(1)
            .AddGarden()
            .SetMaterial("Wood")
            .Build();

        house2.ShowDetails();

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}