namespace TrueRate.FinanceService.Domain.Entities;

public  class FavoriteCurrency
{
    public FavoriteCurrency(string charCode, string name, decimal rate)
    {
        CharCode = charCode;
        Name = name;
        Rate = rate;
    }

    public int Id { get; set; }
    public string CharCode { get; set; } = "";
    public string Name { get; set; } = default!; 
    public decimal Rate { get; set; }
    public ICollection<User> Users { get; set; } = new List<User>();
}
