using MySql.Data.MySqlClient;

namespace CarDecisionSystem.Data.Db
{
    public static class DbConnectionFactory
    {
        public static MySqlConnection Create()
        {
            return new MySqlConnection(
                "server=localhost;user=root;password=;database=CarDecisionDB;");
        }
    }
}