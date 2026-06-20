using HomeTheatre3.Application.DTOs;

namespace HomeTheatre3.Application.Interfaces;

public interface IHomeTheatreService
{
    Task<IEnumerable<HomeTheatreResponseDto>>
        GetAllAsync();

    Task<HomeTheatreResponseDto?>
        GetByIdAsync(int id);

    Task<int>
        CreateAsync(CreateHomeTheatreDto request);

    Task<bool>
        UpdateAsync(int id,
                    CreateHomeTheatreDto request);

    Task<bool>
        DeleteAsync(int id);
}