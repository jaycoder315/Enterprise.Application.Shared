using System.Data;
using Dapper;

namespace Database;

public interface IDapperRepository
{
    T ExecuteSp<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure, string outputParamName = "retVal");
    List<T> GetAll<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure);
    T Get<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure);
    int ExecuteQuery(string query, object? param = null);
    Task<IEnumerable<T>> GetAllAsync<T>(string query, DynamicParameters parameters, CommandType commandType = CommandType.StoredProcedure);
    Task<T?> GetAsync<T>(string query, DynamicParameters parameters, CommandType commandType = CommandType.StoredProcedure);
    Task<int> ExecuteAsync(string query, object? param = null, CommandType commandType = CommandType.Text);
    Task<T> ExecuteSpAsync<T>(string query, DynamicParameters spParams, CommandType commandType = CommandType.StoredProcedure, string outputParamName = "retVal");
}
