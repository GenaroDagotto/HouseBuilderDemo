namespace HouseBuilderDemo;

public class HouseBuilder
{
    private readonly House _house = new House();

    public HouseBuilder SetRooms(int rooms)
    {
        _house.Rooms = rooms;
        return this;
    }

    public HouseBuilder SetFloors(int floors)
    {
        _house.Floors = floors;
        return this;
    }

    public HouseBuilder AddGarage()
    {
        _house.HasGarage = true;
        return this;
    }

    public HouseBuilder AddPool()
    {
        _house.HasPool = true;
        return this;
    }

    public HouseBuilder AddGarden()
    {
        _house.HasGarden = true;
        return this;
    }

    public HouseBuilder SetMaterial(string material)
    {
        _house.Material = material;
        return this;
    }

    public House Build()
    {
        // Aquí podria validar reglas (ej: al menos 1 room) antes de devolver.
        return _house;
    }
}