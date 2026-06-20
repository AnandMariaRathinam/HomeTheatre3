using HomeTheatre3.Application.DTOs;
using HomeTheatre3.Application.Interfaces;
using HomeTheatre3.Domain.Entities;

namespace HomeTheatre3.Application.Services;

public class HomeTheatreService : IHomeTheatreService
{
    private readonly IHomeTheatreRepository _repository;

    public HomeTheatreService(
        IHomeTheatreRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<HomeTheatreResponseDto>>
        GetAllAsync()
    {
        var items =
            await _repository.GetAllAsync();

        return items.Select(x =>
            new HomeTheatreResponseDto
            {
                Id = x.Id,

                Brand = x.Brand,

                Model = x.Model,

                PowerOutput = x.PowerOutput,

                Price = x.Price
            });
    }

    public async Task<HomeTheatreResponseDto?>
        GetByIdAsync(int id)
    {
        var item =
            await _repository.GetByIdAsync(id);

        if (item == null)
            return null;

        return new HomeTheatreResponseDto
        {
            Id = item.Id,

            Brand = item.Brand,

            Model = item.Model,

            PowerOutput = item.PowerOutput,

            Price = item.Price
        };
    }

    public async Task<int>
        CreateAsync(CreateHomeTheatreDto request)
    {
        var entity = new HomeTheatreSystem
        {
            Brand = request.Brand,

            Model = request.Model,

            PowerOutput = request.PowerOutput,

            Price = request.Price
        };

        return await _repository.CreateAsync(entity);
    }

    public async Task<bool>
        UpdateAsync(
            int id,
            CreateHomeTheatreDto request)
    {
        var existing =
            await _repository.GetByIdAsync(id);

        if (existing == null)
            return false;

        existing.Brand = request.Brand;

        existing.Model = request.Model;

        existing.PowerOutput =
            request.PowerOutput;

        existing.Price =
            request.Price;

        return await _repository
            .UpdateAsync(existing);
    }

    public async Task<bool>
        DeleteAsync(int id)
    {
        var existing =
            await _repository.GetByIdAsync(id);

        if (existing == null)
            return false;

        return await _repository
            .DeleteAsync(id);
    }
}