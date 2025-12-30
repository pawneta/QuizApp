using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz.DAL
{
    internal class DBConnection
    {
        private SqliteConnectionStringBuilder stringBuilder = new SqliteConnectionStringBuilder();
        private static DBConnection instance = null;
        public static DBConnection Instance
        {
            get
            {
                if (instance == null)
                    instance = new DBConnection();
                return instance;
            }
        }
        private SqliteConnection connection;
        public SqliteConnection Connection => connection;

        private DBConnection()
        {
            string connectionString = $"Data Source={"quiz.db"};";
            connection = new SqliteConnection(connectionString);
        }
    }
}
