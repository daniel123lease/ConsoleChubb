using CotizaSeguro_consola.Common;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;


namespace CotizaSeguro_consola.Data
{
    class DbContext
    {
        private static SqlConnection _connection;

        private static SqlConnection Connection()
        {
            string sql_connection = String.Empty;

            switch (Convert.ToInt32(ConfigurationManager.AppSettings[Constants.AMBIENTE].ToString()))
            {
                case 0:
                    sql_connection = "sqlConnectionT";
                    break;
                case 1:
                    sql_connection = "sqlConnectionP";
                    break;
                case 2:
                    sql_connection = "sqlConnectionPP";
                    break;
            }

            return _connection = new SqlConnection(ConfigurationManager.ConnectionStrings[sql_connection].ConnectionString);
        }


        public static DataSet executeQueryDatasSet(string query, Dictionary<string, object> parameters = null)
        {
            DataSet answer = new DataSet();
            SqlConnection conn = Connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    conn.Open();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        da.Fill(answer);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }

            return answer;
        }

        public static void executeQuery(string query, Dictionary<string, object> parameters = null)
        {
            SqlConnection conn = Connection();

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null)
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue(param.Key, param.Value ?? DBNull.Value);
                        }
                    }

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
        }
    }
}
