using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using MySql.Data.MySqlClient;
using System.Configuration;
using System.Data;
using NHibernate;

namespace FEESC.Web.App.Pages.REGIM
{
    public class MySQLRegim
    {
        public MySqlConnection getConnection()
        {
            MySqlConnection conn = new MySqlConnection(ConfigurationManager.ConnectionStrings["RegimPmB"].ConnectionString);
            conn.Open();
            return conn;
        }

        public MySqlDataReader executarComando(string sql)
        {
            MySqlConnection conn = getConnection();

            MySqlCommand cmd = new MySqlCommand(sql, conn);

            MySqlDataReader reader = cmd.ExecuteReader(CommandBehavior.CloseConnection);
            return reader;
        }
    }
}
