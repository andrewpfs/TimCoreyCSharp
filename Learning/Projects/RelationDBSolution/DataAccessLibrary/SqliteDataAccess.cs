using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Data.Sqlite;

namespace DataAccessLibrary;

public class SqliteDataAccess
{
    public List<T> LoadData<T, U>(string query, U parameters, string connectionString)
    {
        
        using (IDbConnection connection = new SqliteConnection(connectionString))
        {
            List<T> rows = connection.Query<T>(query, parameters).ToList();
            return rows;
        }
    }

    public void SaveData<T>(string sqlStatement, T parameters, string connectionString)
    {
        using (IDbConnection connection = new SqliteConnection(connectionString))
        {
            connection.Execute(sqlStatement, parameters);
        }
    }
}