using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace reservartionSpectacle
{
    internal class connectionDB
    {
        public string connexion()
        {
            string service = "server=localhost;database=spectacle;user=root;password= ";
            MySqlConnection server = new MySqlConnection(service);
            return server.ConnectionString;
        }
    }
}
