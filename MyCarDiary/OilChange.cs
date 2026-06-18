namespace MyCarDiary;


public class OilChange : ServiceRecord
{
    public string OilSpecification { get; set; }
    public string ManufacturerStandard { get; set; }
    public int MileageAtChange { get; set; }

    public OilChange(int id, DateTime date, decimal cost, string description, 
        string oilSpec, string manufacturerStandard, int mileage) 
        : base(id, date, cost, description)
    {
        OilSpecification = oilSpec;
        ManufacturerStandard = manufacturerStandard;
        MileageAtChange = mileage;
    }

    public override string GetDetails()
    {
        return $"[Id wpisu:{Id}][WYMIANA OLEJU] {Date:yyyy-MM-dd} | {Description} | Koszt: {Cost} PLN | " +
               $"Przebieg: {MileageAtChange} km | Olej: {OilSpecification} ({ManufacturerStandard})";
    }
}