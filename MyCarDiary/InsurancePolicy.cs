namespace MyCarDiary;

public class InsurancePolicy : ServiceRecord
{
    public string PolicyType { get; set; } 
    public DateTime ExpirationDate { get; set; }

    public InsurancePolicy(int id, DateTime date, decimal cost, string description, 
        string policyType, DateTime expirationDate) 
        : base(id, date, cost, description)
    {
        PolicyType = policyType;
        ExpirationDate = expirationDate;
    }

    public override string GetDetails()
    {
        return $"[Id wpisu:{Id}][UBEZPIECZENIE] {Date:yyyy-MM-dd} | {PolicyType} | {Description} | " +
               $"Koszt: {Cost} PLN | Ważna do: {ExpirationDate:yyyy-MM-dd}";
    }
}