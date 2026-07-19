using System.Data;
using Dapper;

namespace Database;

public static class DapperExtensions
{
    public static void AddOutputParameter<T>(this DynamicParameters parameters, string name, DbType dbType, int? size = null)
    {
        if (size.HasValue)
            parameters.Add(name, dbType: dbType, direction: ParameterDirection.Output, size: size.Value);
        else
            parameters.Add(name, dbType: dbType, direction: ParameterDirection.Output);
    }

    public static void AddInputOutputParameter<T>(this DynamicParameters parameters, string name, T value, DbType dbType, int? size = null)
    {
        if (size.HasValue)
            parameters.Add(name, value, dbType, ParameterDirection.InputOutput, size.Value);
        else
            parameters.Add(name, value, dbType, ParameterDirection.InputOutput);
    }

    public static T GetOutput<T>(this DynamicParameters parameters, string name) => parameters.Get<T>(name);

    public static async Task<(IEnumerable<T1> First, IEnumerable<T2> Second)> QueryMultipleAsync<T1, T2>(
        this IDbConnection connection,
        string sql,
        object? param = null,
        IDbTransaction? transaction = null,
        int? commandTimeout = null,
        CommandType? commandType = null)
    {
        using var multi = await connection.QueryMultipleAsync(sql, param, transaction, commandTimeout, commandType);
        var first = await multi.ReadAsync<T1>();
        var second = await multi.ReadAsync<T2>();
        return (first, second);
    }

    public static async Task<(IEnumerable<T1> First, IEnumerable<T2> Second, IEnumerable<T3> Third)> QueryMultipleAsync<T1, T2, T3>(
        this IDbConnection connection,
        string sql,
        object? param = null,
        IDbTransaction? transaction = null,
        int? commandTimeout = null,
        CommandType? commandType = null)
    {
        using var multi = await connection.QueryMultipleAsync(sql, param, transaction, commandTimeout, commandType);
        var first = await multi.ReadAsync<T1>();
        var second = await multi.ReadAsync<T2>();
        var third = await multi.ReadAsync<T3>();
        return (first, second, third);
    }
}
