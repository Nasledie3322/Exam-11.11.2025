using Npgsql;

namespace WebApplication4.Infrastructure;

public class DbContext
{
    private readonly string connectionString="Host=localhost; Port=5432; Database=Exam-NpgSql-Connect; User=postgres; Password=2345;";
        public NpgsqlConnection GetConnect() => new NpgsqlConnection(connectionString);
}