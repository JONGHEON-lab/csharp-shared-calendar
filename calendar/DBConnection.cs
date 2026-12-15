using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace calendar4
{
    internal class DBConnection
    {
        //    private readonly string connectionString =
        //"Server=127.0.0.1;" +
        //"Port=3306;" +
        //"Database=teamproject;" +
        //"Uid=root;" +
        //"Pwd=YOUR_DB_PASSWORD;";
        private readonly string connectionString =
        "Server=127.0.0.1;" +
        "Port=3306;" +
        "Database=teamproject;" +
        "Uid=root;" +
        "Pwd=YOUR_DB_PASSWORD;";
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}