namespace HomeTheatre3.Application.DTOs;

public class CreateHomeTheatreDto
{
    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int PowerOutput { get; set; }

    public decimal Price { get; set; }
}