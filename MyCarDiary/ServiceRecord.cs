namespace MyCarDiary;


public abstract class ServiceRecord
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public decimal Cost { get; set; }
    public string Description { get; set; }

    protected ServiceRecord(int id, DateTime date, decimal cost, string description)
    {
        Id = id;
        Date = date;
        Cost = cost;
        Description = description;
    }

   
    public abstract string GetDetails();
}