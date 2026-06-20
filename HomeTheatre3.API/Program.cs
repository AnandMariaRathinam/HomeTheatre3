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