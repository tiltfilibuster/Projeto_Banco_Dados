using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ProjetoBancoDadosClinicaVet
{
    public class Banco
    {
        private static readonly string connectionString =
            "Server=localhost;Port=3306;Database=Clinica_veteninaria;Uid=root;Pwd=;";

        public static void ExecutarComando(string sql, Dictionary<string, object> parametros = null)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AdicionarParametros(cmd, parametros);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static DataTable Consultar(string sql, Dictionary<string, object> parametros = null)
        {
            var tabela = new DataTable();

            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AdicionarParametros(cmd, parametros);

                    using (var adapter = new MySqlDataAdapter(cmd))
                    {
                        adapter.Fill(tabela);
                    }
                }
            }

            return tabela;
        }

        public static int ExecutarEObterId(string sql, Dictionary<string, object> parametros = null)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new MySqlCommand(sql, conn))
                {
                    AdicionarParametros(cmd, parametros);
                    cmd.ExecuteNonQuery();
                    return Convert.ToInt32(cmd.LastInsertedId);
                }
            }
        }

        private static void AdicionarParametros(MySqlCommand cmd, Dictionary<string, object> parametros)
        {
            if (parametros == null) return;

            foreach (var p in parametros)
            {
                cmd.Parameters.AddWithValue(p.Key, p.Value ?? DBNull.Value);
            }
        }
    }
}
