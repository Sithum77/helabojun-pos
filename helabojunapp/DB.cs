using MySql.Data.MySqlClient;

namespace HelabojunSystem
{
    class DB
    {
        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(
                "server=localhost;database=helabojunsystem;uid=root;pwd=;"
            );
        }
    }
}
