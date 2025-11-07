# 🏠 House Builder - Creational Design Pattern (Builder)

This project demonstrates the use of the **Builder Pattern** in C#.  
The Builder Pattern allows us to **construct complex objects step by step** in a clear and readable way.

---

## 🎯 Goal

To build different types of houses using a `HouseBuilder` without needing large constructors or passing many parameters at once.

---

## 🧱 How the Builder Pattern is Used Here

The project is made up of three main files:

| File | Description |
|------|-------------|
| `House.cs` | Represents the final product (the house) and its properties. |
| `HouseBuilder.cs` | Contains the methods to configure and build the house step by step. |
| `Program.cs` | The client code that uses the builder to create real house objects. |

---

## 🏗️ Example House Construction

```csharp
var house1 = new HouseBuilder()
    .SetRooms(4)
    .SetFloors(2)
    .AddGarage()
    .AddPool()
    .AddGarden()
    .SetMaterial("Brick")
    .Build();

house1.ShowDetails();
