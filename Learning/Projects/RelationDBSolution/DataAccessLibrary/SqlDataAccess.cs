using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;


namespace DataAccessLibrary;

public class SqlDataAccess
{
    public List<T> LoadData<T, U>(string query, U parameters, string connectionString)
    {
        using (IDbConnection connection = new SqlConnection(connectionString))
        {
            List<T> rows = connection.Query<T>(query, parameters).ToList();
            return rows;
        }
    }

    public void SaveData<T>(string sqlStatement, T parameters, string connectionString)
    {
        using (IDbConnection connection = new SqlConnection(connectionString))
        {
            connection.Execute(sqlStatement, parameters);
        }
    }
}