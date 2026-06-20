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