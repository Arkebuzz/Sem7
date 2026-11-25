using Npgsql;

namespace KR_BD {
    static class DB {
        public const string Host = "localhost";
        public const int Port = 5432;
        public const string Database = "rent_sim";
        public const string User = "postgres";

        public static string ConnectionString(string password) {
            var builder = new NpgsqlConnectionStringBuilder {
                Host = Host,
                Port = Port,
                Database = Database,
                Username = User,
                Password = password
            };
            return builder.ConnectionString;
        }
    }
}
