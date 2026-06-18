namespace MyCarDiary;

public class RepairService : ServiceRecord
{
    public string RepairCategory { get; set; }
    public List<string> ReplacedParts { get; set; }

    public RepairService(int id, DateTime date, decimal cost, string description, string repairCategory) 
        : base(id, date, cost, description)
    {
        RepairCategory = repairCategory;
        ReplacedParts = new List<string>();
    }

    public override string GetDetails()
    {
        string parts = ReplacedParts.Count > 0 ? string.Join(", ", ReplacedParts) : "Brak wymienionych części";
        return $"[Id wpisu:{Id}][NAPRAWA] {Date:yyyy-MM-dd}" +
               $" | Kategoria: {RepairCategory} | {Description} | Koszt: {Cost} PLN | Części: {parts}";
    }
}