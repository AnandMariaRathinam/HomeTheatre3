using HomeTheatre3.Domain.Entities;

namespace HomeTheatre3.Application.Interfaces;

public interface IHomeTheatreRepository
{
    Task<IEnumerable<HomeTheatreSystem>>
        GetAllAsync();

    Task<HomeTheatreSystem?>
        GetByIdAsync(int id);

    Task<int>
        CreateAsync(HomeTheatreSystem entity);

    Task<bool>
        UpdateAsync(HomeTheatreSystem entity);

    Task<bool>
        DeleteAsync(int id);
}