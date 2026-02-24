namespace TrueRate.FinanceService.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public ICollection<FavoriteCurrency> FavoriteCurrencies { get; set; } = new List<FavoriteCurrency>();

}