## Enterprise ASP.NET Core .NET 10 + Dapper + SQL Server API

### Project: HomeTheatre3

The project structure:
```
HomeTheatre3

├── HomeTheatre3.API
│   ├── Controllers
│   ├── Middleware
│   ├── Program.cs
│   └── appsettings.json
│
├── HomeTheatre3.Application
│   ├── DTOs
│   ├── Interfaces
│   └── Services
│
├── HomeTheatre3.Domain
│   └── Entities
│
└── HomeTheatre3.Infrastructure
    ├── Data
    └── Repositories
```
## Step 1 - Create SQL Table
```sql
CREATE DATABASE HomeTheatreDb;
GO

USE HomeTheatreDb;
GO

CREATE TABLE HomeTheatreSystem
(
    Id INT IDENTITY(1,1) PRIMARY KEY,

    Brand NVARCHAR(100) NOT NULL,

    Model NVARCHAR(100) NOT NULL,

    PowerOutput INT NOT NULL,

    Price DECIMAL(18,2) NOT NULL
);
```
## Step 2 - Domain Layer

### HomeTheatre3.Domain/Entities/HomeTheatreSystem.cs
```csharp
namespace HomeTheatre3.Domain.Entities;

public class HomeTheatreSystem
{
    public int Id { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int PowerOutput { get; set; }

    public decimal Price { get; set; }
}
```

# Step 3 - DTO Layer

## CreateHomeTheatreDto.cs
```csharp
namespace HomeTheatre3.Application.DTOs;

public class CreateHomeTheatreDto
{
    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int PowerOutput { get; set; }

    public decimal Price { get; set; }
}
```


HomeTheatreResponseDto.cs
```csharp
namespace HomeTheatre3.Application.DTOs;

public class HomeTheatreResponseDto
{
    public int Id { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public int PowerOutput { get; set; }

    public decimal Price { get; set; }
}
```


## Step 4 - Repository Interface

### IHomeTheatreRepository.cs

```csharp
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
```


## Step 5 - Service Interface

### IHomeTheatreService.cs
```csharp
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
```

## Step 6 - SQL Connection Factory

### Infrastructure/Data/SqlConnectionFactory.cs
```csharp
using Microsoft.Data.SqlClient;

using Microsoft.Extensions.Configuration;

using System.Data;

namespace HomeTheatre3.Infrastructure.Data;

public interface ISqlConnectionFactory
{
    IDbConnection CreateConnection();
}

public class SqlConnectionFactory
    : ISqlConnectionFactory
{
    private readonly IConfiguration
        _configuration;

    public SqlConnectionFactory(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(
            _configuration
            .GetConnectionString(
                "DefaultConnection"));
    }
}
```

## Step 7 - Repository

### HomeTheatreRepository.cs
```csharp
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
```

## Step 8 - Service

### HomeTheatreService.cs
```csharp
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
```

### Step 9 - Global Exception Middleware
```csharp
namespace HomeTheatre3.API.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(
        RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(
        HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            context.Response.StatusCode = 500;

            await context.Response
            .WriteAsJsonAsync(
                new
                {
                    Message = ex.Message
                });
        }
    }
}
```

### Step 10 - Controller
```csharp
using Microsoft.AspNetCore.Mvc;

using HomeTheatre3.Application.DTOs;
using HomeTheatre3.Application.Interfaces;

namespace HomeTheatre3.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HomeTheatreController : ControllerBase
{
    private readonly IHomeTheatreService _service;

    public HomeTheatreController(
        IHomeTheatreService service)
    {
        _service = service;
    }

    // GET: api/HomeTheatre

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result =
            await _service.GetAllAsync();

        return Ok(result);
    }


    // GET: api/HomeTheatre/1

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result =
            await _service.GetByIdAsync(id);

        if (result == null)
        {
            return NotFound(new
            {
                Message = "Record not found"
            });
        }

        return Ok(result);
    }


    // POST: api/HomeTheatre

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateHomeTheatreDto request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var id =
            await _service.CreateAsync(request);

        return Ok(new
        {
            Message = "Created Successfully",

            Id = id
        });
    }


    // PUT: api/HomeTheatre/1

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,

        [FromBody]
        CreateHomeTheatreDto request)
    {
        var result =
            await _service.UpdateAsync(
                id,
                request);

        if (!result)
        {
            return NotFound(new
            {
                Message = "Record not found"
            });
        }

        return Ok(new
        {
            Message = "Updated Successfully"
        });
    }


    // DELETE: api/HomeTheatre/1

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(
        int id)
    {
        var result =
            await _service.DeleteAsync(id);

        if (!result)
        {
            return NotFound(new
            {
                Message = "Record not found"
            });
        }

        return Ok(new
        {
            Message = "Deleted Successfully"
        });
    }
}
```
### Step 11 - appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection":   "Server=localhost;Database=HomeTheatreDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### Step 12 - Program.cs
```csharp
using HomeTheatre3.API.Middleware;

using HomeTheatre3.Application.Interfaces;

using HomeTheatre3.Application.Services;

using HomeTheatre3.Infrastructure.Data;

using HomeTheatre3.Infrastructure.Repositories;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();


// Dependency Injection

builder.Services.AddScoped<
    ISqlConnectionFactory,
    SqlConnectionFactory>();

builder.Services.AddScoped<
    IHomeTheatreRepository,
    HomeTheatreRepository>();

builder.Services.AddScoped<
    IHomeTheatreService,
    HomeTheatreService>();


var app = builder.Build();


app.UseSwagger();

app.UseSwaggerUI();

app.UseHttpsRedirection();

app.UseMiddleware<ExceptionMiddleware>();

app.MapControllers();

app.Run();
```

### Step 13 - Build
```bash
dotnet clean

dotnet restore

dotnet build
```

Expected :
```
Build succeeded.
```

### Step 14 - Run
```csharp
cd HomeTheatre3.API
dotnet run
```

### Step 15 - Test
```
GET

https://localhost:xxxx/api/HomeTheatre
```
Expected Response:
```json
[
  {
    "id": 1,
    "brand": "Sony",
    "model": "HT-S20R",
    "powerOutput": 400,
    "price": 18999
  }
]
```



