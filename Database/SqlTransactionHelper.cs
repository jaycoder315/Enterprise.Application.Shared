using System.Data;

namespace Database;

public static class SqlTransactionHelper
{
    public static T ExecuteInTransaction<T>(IDbConnection connection, Func<IDbConnection, IDbTransaction, T> action, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(action);

        if (connection.State == ConnectionState.Closed)
            connection.Open();

        using var transaction = connection.BeginTransaction(isolationLevel);
        try
        {
            var result = action(connection, transaction);
            transaction.Commit();
            return result;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static void ExecuteInTransaction(IDbConnection connection, Action<IDbConnection, IDbTransaction> action, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        ExecuteInTransaction(connection, (conn, tx) =>
        {
            action(conn, tx);
            return true;
        }, isolationLevel);
    }

    public static async Task<T> ExecuteInTransactionAsync<T>(IDbConnection connection, Func<IDbConnection, IDbTransaction, Task<T>> action, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        ArgumentNullException.ThrowIfNull(connection);
        ArgumentNullException.ThrowIfNull(action);

        if (connection.State == ConnectionState.Closed)
            connection.Open();

        using var transaction = connection.BeginTransaction(isolationLevel);
        try
        {
            var result = await action(connection, transaction);
            transaction.Commit();
            return result;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    public static async Task ExecuteInTransactionAsync(IDbConnection connection, Func<IDbConnection, IDbTransaction, Task> action, IsolationLevel isolationLevel = IsolationLevel.ReadCommitted)
    {
        await ExecuteInTransactionAsync(connection, async (conn, tx) =>
        {
            await action(conn, tx);
            return true;
        }, isolationLevel);
    }
}
