namespace HomeTheatre3.Domain.Entities;

public class HomeTheatreSystem
{
    public int Id { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int PowerOutput { get; set; }

    public decimal Price { get; set; }
}