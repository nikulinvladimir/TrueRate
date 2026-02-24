namespace TrueRate.CurrencyService.Domain.Entities;

public class Currency
{
    public int Id { get; set; }
    public string ValuteId { get; set; } = "";
    public string CharCode { get; set; } = ""; 
    public string NumCode { get; set; } = "";
    public string Name { get; set; } = "";
    public int Nominal { get; set; }
    public decimal ValueRub { get; set; }  
}
