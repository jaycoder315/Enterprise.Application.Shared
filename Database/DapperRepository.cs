using System.Data;
using Dapper;

namespace Database;

public class DapperRepository : IDapperRepository
{
    private readonly IDbConnectionFactory _connectionFactory;
    private readonly int _commandTimeout;

    public DapperRepository(IDbConnectionFactory connectionFactory, int commandTimeout = 120)
    {
        _connectionFactory = connectionFactory ?? throw new ArgumentNullException(nameof(connectionFactory));
        _commandTimeout = commandTimeout;
    }

    public int ExecuteQuery(string query, object? param = null)
    {
        using var connection = _connectionFactory.CreateConnection();
        OpenIfNeeded(connection);
        return connection.Execute(query, param, commandTimeout: _commandTimeout);
    }

    public T ExecuteSp<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure, string outputParamName = "retVal")
    {
        using var connection = _connectionFactory.CreateConnection();
        OpenIfNeeded(connection);

        return SqlTransactionHelper.ExecuteInTransaction(connection, (conn, transaction) =>
        {
            conn.Query<T>(query, spParams, commandType: commandType, transaction: transaction, commandTimeout: _commandTimeout);
            return spParams.Get<T>(outputParamName);
        });
    }

    public T Get<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure)
    {
        using var connection = _connectionFactory.CreateConnection();
        return connection.QueryFirstOrDefault<T>(sql: query, param: spParams, commandType: commandType, commandTimeout: _commandTimeout)!;
    }

    public List<T> GetAll<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure)
    {
        using var connection = _connectionFactory.CreateConnection();
        return connection.Query<T>(query, spParams, commandType: commandType, commandTimeout: _commandTimeout).ToList();
    }

    public async Task<IEnumerable<T>> GetAllAsync<T>(string query, DynamicParameters parameters, CommandType commandType = CommandType.StoredProcedure)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryAsync<T>(query, parameters, commandType: commandType, commandTimeout: _commandTimeout);
    }

    public async Task<T?> GetAsync<T>(string query, DynamicParameters parameters, CommandType commandType = CommandType.StoredProcedure)
    {
        using var connection = _connectionFactory.CreateConnection();
        return await connection.QueryFirstOrDefaultAsync<T>(query, parameters, commandType: commandType, commandTimeout: _commandTimeout);
    }

    public async Task<int> ExecuteAsync(string query, object? param = null, CommandType commandType = CommandType.Text)
    {
        using var connection = _connectionFactory.CreateConnection();
        OpenIfNeeded(connection);
        return await connection.ExecuteAsync(query, param, commandType: commandType, commandTimeout: _commandTimeout);
    }

    public async Task<T> ExecuteSpAsync<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure, string outputParamName = "retVal")
    {
        using var connection = _connectionFactory.CreateConnection();
        OpenIfNeeded(connection);

        return await SqlTransactionHelper.ExecuteInTransactionAsync(connection, async (conn, transaction) =>
        {
            await conn.QueryAsync<T>(query, spParams, commandType: commandType, transaction: transaction, commandTimeout: _commandTimeout);
            return spParams.Get<T>(outputParamName);
        });
    }

    private static void OpenIfNeeded(IDbConnection connection)
    {
        if (connection.State == ConnectionState.Closed)
            connection.Open();
    }
}
