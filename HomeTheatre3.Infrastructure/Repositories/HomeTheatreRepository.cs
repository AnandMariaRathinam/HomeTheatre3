using Dapper;

using HomeTheatre3.Application.Interfaces;

using HomeTheatre3.Domain.Entities;

using HomeTheatre3.Infrastructure.Data;

namespace HomeTheatre3.Infrastructure.Repositories;

public class HomeTheatreRepository
    : IHomeTheatreRepository
{
    private readonly ISqlConnectionFactory
        _connectionFactory;

    public HomeTheatreRepository(
        ISqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IEnumerable<HomeTheatreSystem>>
        GetAllAsync()
    {
        const string sql =
        @"SELECT *

          FROM HomeTheatreSystem";

        using var connection =
            _connectionFactory.CreateConnection();

        return await connection
            .QueryAsync<HomeTheatreSystem>(
                sql);
    }

    public async Task<HomeTheatreSystem?>
        GetByIdAsync(int id)
    {
        const string sql =
        @"SELECT *

          FROM HomeTheatreSystem

          WHERE Id=@Id";

        using var connection =
            _connectionFactory.CreateConnection();

        return await connection
            .QueryFirstOrDefaultAsync<HomeTheatreSystem>(
                sql,
                new { Id = id });
    }

    public async Task<int>
        CreateAsync(
            HomeTheatreSystem entity)
    {
        const string sql =
        @"INSERT INTO HomeTheatreSystem
        (
            Brand,
            Model,
            PowerOutput,
            Price
        )

        VALUES
        (
            @Brand,
            @Model,
            @PowerOutput,
            @Price
        );

        SELECT CAST(SCOPE_IDENTITY() AS INT);";

        using var connection =
            _connectionFactory.CreateConnection();

        return await connection
            .ExecuteScalarAsync<int>(
                sql,
                entity);
    }

    public async Task<bool>
        UpdateAsync(
            HomeTheatreSystem entity)
    {
        const string sql =
        @"UPDATE HomeTheatreSystem

          SET

          Brand=@Brand,

          Model=@Model,

          PowerOutput=@PowerOutput,

          Price=@Price

          WHERE Id=@Id";

        using var connection =
            _connectionFactory.CreateConnection();

        var rows =
            await connection.ExecuteAsync(
                sql,
                entity);

        return rows > 0;
    }

    public async Task<bool>
        DeleteAsync(int id)
    {
        const string sql =
        @"DELETE FROM HomeTheatreSystem

          WHERE Id=@Id";

        using var connection =
            _connectionFactory.CreateConnection();

        var rows =
            await connection.ExecuteAsync(
                sql,
                new { Id = id });

        return rows > 0;
    }
}