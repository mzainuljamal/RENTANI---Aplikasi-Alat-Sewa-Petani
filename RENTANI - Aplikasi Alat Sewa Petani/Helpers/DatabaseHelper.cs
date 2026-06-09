using Npgsql;

namespace RENTANI.Helpers;
public class DatabaseHelper
{
    private static string connString = 
        "Host=localhost;Port=5432;" +
        "Database=RENTANI;" +
        "Username=postgres;" +
        "Password=jeje123";

    public static NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connString);
    }
}
