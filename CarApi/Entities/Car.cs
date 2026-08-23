namespace CarApi.Entities;

internal class Car
{
    public Guid Id { get; init; }
    public string Name { get; init; } = "Jaguar";

    public Car() { }

    public Car(Guid id, string name)
    {
        Id = id;
        Name = name;
    }
}