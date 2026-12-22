using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace KargoTakip
{
    internal static class Db
    {
        private static readonly string ConnStr =
            ConfigurationManager.ConnectionStrings["KargoDB"].ConnectionString;

        public static DataTable Query(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(spName, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public static DataSet QueryDataSet(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(spName, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                var ds = new DataSet();
                da.Fill(ds);
                return ds;
            }
        }

        public static object Scalar(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int Execute(string spName, params SqlParameter[] parameters)
        {
            using (var conn = new SqlConnection(ConnStr))
            using (var cmd = new SqlCommand(spName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 30;
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }
    }
}
