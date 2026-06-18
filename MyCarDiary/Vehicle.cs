namespace MyCarDiary;

// 1. Klasa bazowa reprezentująca pojazd
public class Vehicle
{
    public string Make { get; set; }
    public string Model { get; set; }
    public string EngineSpecification { get; set; }
    public int Year { get; set; }
    public int CurrentMileage { get; set; }

    public Vehicle(string make, string model, string engineSpec, int year, int mileage)
    {
        Make = make;
        Model = model;
        EngineSpecification = engineSpec;
        Year = year;
        CurrentMileage = mileage;
    }
}
