using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace DeviceManagement.DAL
{
    public static class DBConnection
    {
        private static readonly string connectionString =
            ConfigurationManager
                .ConnectionStrings["DeviceDB"]
                .ConnectionString;

        public static NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(connectionString);
        }
    }
}
